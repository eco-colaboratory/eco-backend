using Application.DTOs.Shop;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IAdminShopService
    {
        Task<(ApiResponse<List<AdminShopCatalogItemDto>>? Success, ApiError? Error)> GetCatalogAsync();
        Task<(ApiResponse<AdminShopCatalogItemDto>? Success, ApiError? Error)> UpdatePriceAsync(string prefixedId, int price);
    }
}
