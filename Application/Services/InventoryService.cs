using Application.DTOs.Inventory;
using Application.DTOs.Shop;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InventoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<InventoryDto>? Success, ApiError? Error)> GetInventoryAsync(string userId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var inventory = await _unitOfWork.Inventories.GetByUserIdWithDetailsAsync(userGuid);
            if (inventory == null)
            {
                await _unitOfWork.BeginTransactionAsync();
                inventory = new UserInventory { UserId = userGuid };
                await _unitOfWork.Inventories.AddAsync(inventory);
                await _unitOfWork.CommitAsync();
            }

            return (ApiResponse<InventoryDto>.Create(_mapper.Map<InventoryDto>(inventory), Constant.Success.InventoryRetrieved), null);
        }

        public async Task<(ApiResponse<ShopReceiptDto>? Success, ApiError? Error)> BuyItemAsync(string userId, BuyItemRequest request)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(401, Constant.Error.InvalidUserId));

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));

            int unitPrice;
            string itemName;
            if (request.ItemId.HasValue)
            {
                var item = await _unitOfWork.Items.GetByIdAsync(request.ItemId.Value);
                if (item == null || item.IsDeleted || !item.IsActive)
                    return (null, ApiError.Create(404, Constant.Error.ShopItemNotFound));
                unitPrice = item.Price;
                itemName = item.Name;
            }
            else if (request.FlowerTemplateId.HasValue)
            {
                var template = await _unitOfWork.FlowerTemplates.GetByIdAsync(request.FlowerTemplateId.Value);
                if (template == null || template.IsDeleted || !template.IsActive)
                    return (null, ApiError.Create(404, Constant.Error.ShopItemNotFound));
                unitPrice = (int)template.BasePrice;
                itemName = template.Name;
            }
            else if (request.DecorId.HasValue)
            {
                var decor = await _unitOfWork.Decors.GetByIdAsync(request.DecorId.Value);
                if (decor == null || decor.IsDeleted)
                    return (null, ApiError.Create(404, Constant.Error.ShopItemNotFound));
                unitPrice = decor.Price;
                itemName = decor.Name;
            }
            else
            {
                return (null, ApiError.Create(400, Constant.Error.ShopItemNotFound));
            }

            int totalCost = unitPrice * request.Quantity;
            if (user.Currency < totalCost)
                return (null, ApiError.Create(400, Constant.Error.InsufficientCurrency));

            var (receipt, upsertError) = await UpsertInventoryItemAsync(
                userGuid, request.ItemId, request.FlowerTemplateId, request.DecorId, request.Quantity, itemName);
            if (upsertError != null) return (null, upsertError);

            user.Currency -= totalCost;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.CommitAsync();

            receipt!.RemainingCurrency = user.Currency;
            return (ApiResponse<ShopReceiptDto>.Create(receipt, Constant.Success.ItemPurchased), null);
        }

        public async Task<(ApiResponse<ShopReceiptDto>? Success, ApiError? Error)> GrantItemAsync(GrantItemRequest request)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.TargetUserId);
            if (user == null)
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));

            string itemName;
            if (request.ItemId.HasValue)
            {
                var item = await _unitOfWork.Items.GetByIdAsync(request.ItemId.Value);
                if (item == null || item.IsDeleted)
                    return (null, ApiError.Create(404, Constant.Error.ShopItemNotFound));
                itemName = item.Name;
            }
            else
            {
                var template = await _unitOfWork.FlowerTemplates.GetByIdAsync(request.FlowerTemplateId!.Value);
                if (template == null || template.IsDeleted)
                    return (null, ApiError.Create(404, Constant.Error.ShopItemNotFound));
                itemName = template.Name;
            }

            var (receipt, upsertError) = await UpsertInventoryItemAsync(
                request.TargetUserId, request.ItemId, request.FlowerTemplateId, null, request.Quantity, itemName);
            if (upsertError != null) return (null, upsertError);

            await _unitOfWork.CommitAsync();
            receipt!.RemainingCurrency = user.Currency;
            return (ApiResponse<ShopReceiptDto>.Create(receipt, Constant.Success.ItemGranted), null);
        }

        // Shared upsert: add quantity to existing InventoryItem or create new one.
        // Does NOT commit — caller is responsible for the full transaction boundary.
        private async Task<(ShopReceiptDto? Receipt, ApiError? Error)> UpsertInventoryItemAsync(
            Guid targetUserId, Guid? itemId, Guid? flowerTemplateId, Guid? decorId, int quantity, string itemName)
        {
            var inventory = await _unitOfWork.Inventories.GetByUserIdTrackedAsync(targetUserId);
            if (inventory == null)
            {
                inventory = new UserInventory { UserId = targetUserId };
                await _unitOfWork.Inventories.AddAsync(inventory);
            }

            InventoryItem? existing;
            if (itemId.HasValue)
                existing = await _unitOfWork.Inventories.GetInventoryItemByItemIdAsync(inventory.Id, itemId.Value);
            else if (flowerTemplateId.HasValue)
                existing = await _unitOfWork.Inventories.GetInventoryItemByFlowerTemplateIdAsync(inventory.Id, flowerTemplateId.Value);
            else
                existing = decorId.HasValue
                    ? await _unitOfWork.Inventories.GetInventoryItemByDecorIdAsync(inventory.Id, decorId.Value)
                    : null;

            int finalQuantity;
            if (existing != null)
            {
                existing.Quantity += quantity;
                _unitOfWork.Inventories.UpdateInventoryItem(existing);
                finalQuantity = existing.Quantity;
            }
            else
            {
                var newItem = new InventoryItem
                {
                    InventoryId = inventory.Id,
                    ItemId = itemId,
                    FlowerTemplateId = flowerTemplateId,
                    DecorId = decorId,
                    Quantity = quantity
                };
                await _unitOfWork.Inventories.AddInventoryItemAsync(newItem);
                finalQuantity = quantity;
            }

            return (new ShopReceiptDto
            {
                ItemName = itemName,
                QuantityAdded = quantity,
                TotalQuantity = finalQuantity,
                RemainingCurrency = 0
            }, null);
        }
    }
}
