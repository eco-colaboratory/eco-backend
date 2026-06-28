using Application.DTOs.Shop;
using Application.Helpers;
using Application.Interfaces;
using Domain.Repositories;

namespace Application.Services
{
    public class AdminShopService : IAdminShopService
    {

        private readonly IUnitOfWork _unitOfWork;

        public AdminShopService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(ApiResponse<List<AdminShopCatalogItemDto>>? Success, ApiError? Error)> GetCatalogAsync()
        {
            var catalog = new List<AdminShopCatalogItemDto>();

            var items = await _unitOfWork.Items.GetAllAsync(false);
            foreach (var item in items.Where(i => !i.IsDeleted))
                catalog.Add(new AdminShopCatalogItemDto
                {
                    Id = $"{ShopPrefixes.Item}{item.Id}",
                    Name = item.Name,
                    Price = item.Price,
                    Category = "Consumable",
                    ImageUrl = item.ImageUrl,
                    IsActive = item.IsActive
                });

            var templates = await _unitOfWork.FlowerTemplates.GetAllAsync(false);
            foreach (var t in templates.Where(t => !t.IsDeleted))
                catalog.Add(new AdminShopCatalogItemDto
                {
                    Id = $"{ShopPrefixes.Seed}{t.Id}",
                    Name = t.Name,
                    Price = t.BasePrice,
                    Category = "Seed",
                    ImageUrl = t.ImageUrl,
                    IsActive = t.IsActive
                });

            var decors = await _unitOfWork.Decors.GetAllAsync(false);
            foreach (var d in decors.Where(d => !d.IsDeleted))
                catalog.Add(new AdminShopCatalogItemDto
                {
                    Id = $"{ShopPrefixes.Deco}{d.Id}",
                    Name = d.Name,
                    Price = d.Price,
                    Category = "Decoration",
                    ImageUrl = d.ImageUrl,
                    IsActive = true
                });

            var characters = await _unitOfWork.CharacterConfigs.GetAllAsync(false);
            foreach (var c in characters)
                catalog.Add(new AdminShopCatalogItemDto
                {
                    Id = $"{ShopPrefixes.Character}{c.CharacterIndex}",
                    Name = c.Name,
                    Price = c.Price,
                    Category = "Character",
                    ImageUrl = string.Empty,
                    IsActive = c.IsActive
                });

            var packages = await _unitOfWork.CoinPackages.GetAllAsync(false);
            foreach (var p in packages.Where(p => !p.IsDeleted))
                catalog.Add(new AdminShopCatalogItemDto
                {
                    Id = $"{ShopPrefixes.Package}{p.Id}",
                    Name = $"{p.CoinAmount} Coins",
                    Price = p.PriceVnd,
                    Category = "CoinPackage",
                    ImageUrl = string.Empty,
                    IsActive = p.IsActive
                });

            return (ApiResponse<List<AdminShopCatalogItemDto>>.Create(catalog, Constant.Success.AdminShopCatalogRetrieved), null);
        }

        public async Task<(ApiResponse<AdminShopCatalogItemDto>? Success, ApiError? Error)> UpdatePriceAsync(string prefixedId, int price)
        {
            if (price < 0)
                return (null, ApiError.Create(400, Constant.Error.ShopItemPriceInvalid));

            var colonIdx = prefixedId.IndexOf(':');
            if (colonIdx < 0)
                return (null, ApiError.Create(400, Constant.Error.ShopItemPrefixInvalid));

            var prefix = prefixedId[..(colonIdx + 1)];
            var rawId = prefixedId[(colonIdx + 1)..];

            if (prefix.Equals(ShopPrefixes.Item, StringComparison.OrdinalIgnoreCase))
            {
                if (!Guid.TryParse(rawId, out var guid))
                    return (null, ApiError.Create(400, Constant.Error.ShopItemPrefixInvalid));
                var item = await _unitOfWork.Items.GetByIdAsync(guid);
                if (item == null || item.IsDeleted)
                    return (null, ApiError.Create(404, Constant.Error.ItemNotFound));
                item.Price = price;
                item.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.BeginTransactionAsync();
                _unitOfWork.Items.Update(item);
                var (_, conflict) = await _unitOfWork.TryCommitAsync();
                if (conflict) return (null, ApiError.Create(409, Constant.Error.ShopItemPriceConflict));
                return (ApiResponse<AdminShopCatalogItemDto>.Create(ToDto(ShopPrefixes.Item, item.Id.ToString(), item.Name, price, "Consumable", item.ImageUrl, item.IsActive), Constant.Success.AdminShopPriceUpdated), null);
            }

            if (prefix.Equals(ShopPrefixes.Seed, StringComparison.OrdinalIgnoreCase))
            {
                if (!Guid.TryParse(rawId, out var guid))
                    return (null, ApiError.Create(400, Constant.Error.ShopItemPrefixInvalid));
                var template = await _unitOfWork.FlowerTemplates.GetByIdAsync(guid);
                if (template == null || template.IsDeleted)
                    return (null, ApiError.Create(404, Constant.Error.FlowerTemplateNotFound));
                template.BasePrice = price;
                template.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.BeginTransactionAsync();
                _unitOfWork.FlowerTemplates.Update(template);
                var (_, conflict) = await _unitOfWork.TryCommitAsync();
                if (conflict) return (null, ApiError.Create(409, Constant.Error.ShopItemPriceConflict));
                return (ApiResponse<AdminShopCatalogItemDto>.Create(ToDto(ShopPrefixes.Seed, template.Id.ToString(), template.Name, price, "Seed", template.ImageUrl, template.IsActive), Constant.Success.AdminShopPriceUpdated), null);
            }

            if (prefix.Equals(ShopPrefixes.Deco, StringComparison.OrdinalIgnoreCase))
            {
                if (!Guid.TryParse(rawId, out var guid))
                    return (null, ApiError.Create(400, Constant.Error.ShopItemPrefixInvalid));
                var decor = await _unitOfWork.Decors.GetByIdAsync(guid);
                if (decor == null || decor.IsDeleted)
                    return (null, ApiError.Create(404, Constant.Error.DecorNotFound));
                decor.Price = price;
                decor.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.BeginTransactionAsync();
                _unitOfWork.Decors.Update(decor);
                var (_, conflict) = await _unitOfWork.TryCommitAsync();
                if (conflict) return (null, ApiError.Create(409, Constant.Error.ShopItemPriceConflict));
                return (ApiResponse<AdminShopCatalogItemDto>.Create(ToDto(ShopPrefixes.Deco, decor.Id.ToString(), decor.Name, price, "Decoration", decor.ImageUrl, true), Constant.Success.AdminShopPriceUpdated), null);
            }

            if (prefix.Equals(ShopPrefixes.Character, StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(rawId, out var charIdx) || charIdx < 0)
                    return (null, ApiError.Create(400, Constant.Error.ShopItemPrefixInvalid));
                var config = await _unitOfWork.CharacterConfigs.GetByCharacterIndexAsync(charIdx);
                if (config == null)
                    return (null, ApiError.Create(404, Constant.Error.CharacterConfigNotFound));
                config.Price = price;
                config.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.BeginTransactionAsync();
                _unitOfWork.CharacterConfigs.Update(config);
                var (_, conflict) = await _unitOfWork.TryCommitAsync();
                if (conflict) return (null, ApiError.Create(409, Constant.Error.ShopItemPriceConflict));
                return (ApiResponse<AdminShopCatalogItemDto>.Create(ToDto(ShopPrefixes.Character, charIdx.ToString(), config.Name, price, "Character", string.Empty, config.IsActive), Constant.Success.AdminShopPriceUpdated), null);
            }

            if (prefix.Equals(ShopPrefixes.Package, StringComparison.OrdinalIgnoreCase))
            {
                if (!Guid.TryParse(rawId, out var guid))
                    return (null, ApiError.Create(400, Constant.Error.ShopItemPrefixInvalid));
                var package = await _unitOfWork.CoinPackages.GetByIdAsync(guid);
                if (package == null || package.IsDeleted)
                    return (null, ApiError.Create(404, Constant.Error.CoinPackageNotFound));
                package.PriceVnd = price;
                package.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.BeginTransactionAsync();
                _unitOfWork.CoinPackages.Update(package);
                var (_, conflict) = await _unitOfWork.TryCommitAsync();
                if (conflict) return (null, ApiError.Create(409, Constant.Error.ShopItemPriceConflict));
                return (ApiResponse<AdminShopCatalogItemDto>.Create(ToDto(ShopPrefixes.Package, package.Id.ToString(), $"{package.CoinAmount} Coins", price, "CoinPackage", string.Empty, package.IsActive), Constant.Success.AdminShopPriceUpdated), null);
            }

            return (null, ApiError.Create(400, Constant.Error.ShopItemPrefixInvalid));
        }

        private static AdminShopCatalogItemDto ToDto(string prefix, string rawId, string name, int price, string category, string imageUrl, bool isActive)
            => new() { Id = $"{prefix}{rawId}", Name = name, Price = price, Category = category, ImageUrl = imageUrl, IsActive = isActive };
    }
}
