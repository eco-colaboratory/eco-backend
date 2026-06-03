using Application.DTOs.Inventory;
using Application.DTOs.Shop;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IInventoryService
    {
        Task<(ApiResponse<InventoryDto>? Success, ApiError? Error)> GetInventoryAsync(string userId);
        Task<(ApiResponse<ShopReceiptDto>? Success, ApiError? Error)> BuyItemAsync(string userId, BuyItemRequest request);
        Task<(ApiResponse<ShopReceiptDto>? Success, ApiError? Error)> GrantItemAsync(GrantItemRequest request);
    }
}
