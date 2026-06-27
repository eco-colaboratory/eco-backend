using Application.DTOs.Shop;
using Application.Helpers;
using Application.Interfaces;
using Domain.Repositories;

namespace Application.Services
{
    public class ShopService : IShopService
    {
        private const string ItemPrefix = "item:";
        private const string SeedPrefix = "seed:";
        private const string DecoPrefix = "deco:";
        private const string CharacterPrefix = "character:";

        private static readonly Dictionary<int, int> CharacterPrices = new()
        {
            { 0, 0 },
            { 1, 10000 },
        };

        private readonly IUnitOfWork _unitOfWork;
        private readonly IInventoryService _inventoryService;

        public ShopService(IUnitOfWork unitOfWork, IInventoryService inventoryService)
        {
            _unitOfWork = unitOfWork;
            _inventoryService = inventoryService;
        }

        public async Task<(ApiResponse<List<ShopCatalogItemDto>>? Success, ApiError? Error)> GetCatalogAsync(string? category)
        {
            var items = await _unitOfWork.Items.GetAllAsync(false);
            var templates = await _unitOfWork.FlowerTemplates.GetAllAsync(false);

            var catalog = new List<ShopCatalogItemDto>();

            foreach (var item in items.Where(i => !i.IsDeleted && i.IsActive))
            {
                catalog.Add(new ShopCatalogItemDto
                {
                    Id = $"{ItemPrefix}{item.Id}",
                    Name = item.Name,
                    Description = string.Empty,
                    Price = item.Price,
                    Category = "Consumable",
                    ImageUrl = item.ImageUrl,
                    IsActive = item.IsActive
                });
            }

            foreach (var template in templates.Where(t => !t.IsDeleted && t.IsActive))
            {
                catalog.Add(new ShopCatalogItemDto
                {
                    Id = $"{SeedPrefix}{template.Id}",
                    Name = template.Name,
                    Description = string.Empty,
                    Price = template.BasePrice,
                    Category = "Seed",
                    ImageUrl = template.ImageUrl,
                    IsActive = template.IsActive
                });
            }

            var decors = await _unitOfWork.Decors.GetAllAsync(false);
            foreach (var decor in decors.Where(d => !d.IsDeleted))
            {
                catalog.Add(new ShopCatalogItemDto
                {
                    Id = $"{DecoPrefix}{decor.Id}",
                    Name = decor.Name,
                    Description = string.Empty,
                    Price = decor.Price,
                    Category = "Decoration",
                    ImageUrl = decor.ImageUrl,
                    IsActive = true
                });
            }

            if (!string.IsNullOrWhiteSpace(category))
                catalog = catalog.Where(c => c.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

            return (ApiResponse<List<ShopCatalogItemDto>>.Create(catalog, Constant.Success.ShopCatalogRetrieved), null);
        }

        public async Task<(ApiResponse<ShopReceiptDto>? Success, ApiError? Error)> PurchaseAsync(string userId, string prefixedId, int quantity)
        {
            if (!Guid.TryParse(userId, out _))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));
            if (quantity < 1)
                return (null, ApiError.Create(400, Constant.Validation.QuantityMustBeAtLeastOne));

            BuyItemRequest request;
            if (prefixedId.StartsWith(ItemPrefix, StringComparison.OrdinalIgnoreCase))
            {
                if (!Guid.TryParse(prefixedId[ItemPrefix.Length..], out var itemGuid))
                    return (null, ApiError.Create(400, Constant.Error.InvalidItemId));
                request = new BuyItemRequest { ItemId = itemGuid, Quantity = quantity };
            }
            else if (prefixedId.StartsWith(SeedPrefix, StringComparison.OrdinalIgnoreCase))
            {
                if (!Guid.TryParse(prefixedId[SeedPrefix.Length..], out var templateGuid))
                    return (null, ApiError.Create(400, Constant.Error.InvalidFlowerTemplateId));
                request = new BuyItemRequest { FlowerTemplateId = templateGuid, Quantity = quantity };
            }
            else if (prefixedId.StartsWith(DecoPrefix, StringComparison.OrdinalIgnoreCase))
            {
                if (!Guid.TryParse(prefixedId[DecoPrefix.Length..], out var decorGuid))
                    return (null, ApiError.Create(400, Constant.Error.InvalidItemId));
                request = new BuyItemRequest { DecorId = decorGuid, Quantity = quantity };
            }
            else if (prefixedId.StartsWith(CharacterPrefix, StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(prefixedId[CharacterPrefix.Length..], out var charIdx) || !CharacterPrices.ContainsKey(charIdx))
                    return (null, ApiError.Create(400, Constant.Error.ShopItemNotFound));
                return await PurchaseCharacterAsync(userId, charIdx);
            }
            else
            {
                return (null, ApiError.Create(400, Constant.Error.ShopItemNotFound));
            }

            return await _inventoryService.BuyItemAsync(userId, request);
        }

        private async Task<(ApiResponse<ShopReceiptDto>? Success, ApiError? Error)> PurchaseCharacterAsync(string userId, int charIdx)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));

            var owned = System.Text.Json.JsonSerializer.Deserialize<List<int>>(
                string.IsNullOrEmpty(user.OwnedCharacterIndices) ? "[0]" : user.OwnedCharacterIndices)
                ?? new List<int> { 0 };

            if (owned.Contains(charIdx))
                return (null, ApiError.Create(400, Constant.Error.CharacterAlreadyOwned));

            var price = CharacterPrices[charIdx];
            if (price > 0)
            {
                if (user.Currency < price)
                    return (null, ApiError.Create(400, Constant.Error.InsufficientCurrency));
                user.Currency -= price;
            }

            owned.Add(charIdx);
            user.OwnedCharacterIndices = System.Text.Json.JsonSerializer.Serialize(owned);

            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.Users.Update(user);
            var result = await _unitOfWork.CommitAsync();

            if (result <= 0)
                return (null, ApiError.Create(500, Constant.Error.FailedToUpdateUser));

            return (ApiResponse<ShopReceiptDto>.Create(new ShopReceiptDto
            {
                ItemName = $"Nhân vật {charIdx}",
                QuantityAdded = 1,
                TotalQuantity = owned.Count,
                RemainingCurrency = user.Currency,
                OwnedCharacters = owned,
            }, Constant.Success.ItemPurchased), null);
        }
    }
}
