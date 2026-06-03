using Application.DTOs.Shop;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IShopService
    {
        Task<(ApiResponse<List<ShopCatalogItemDto>>? Success, ApiError? Error)> GetCatalogAsync(string? category);
        Task<(ApiResponse<ShopReceiptDto>? Success, ApiError? Error)> PurchaseAsync(string userId, string prefixedId, int quantity);
    }
}
