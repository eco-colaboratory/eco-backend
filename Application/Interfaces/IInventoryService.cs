using Application.DTOs.Inventory;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IInventoryService
    {
        Task<(ApiResponse<InventoryDto>? Success, ApiError? Error)> GetInventoryAsync(string userId);
    }
}
