using Application.DTOs.Payment;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IAdminCoinPackageService
    {
        Task<(ApiResponse<List<AdminCoinPackageDto>>? Success, ApiError? Error)> GetAllAsync();
        Task<(ApiResponse<AdminCoinPackageDto>? Success, ApiError? Error)> CreateAsync(int priceVnd, int coinAmount);
        Task<(ApiResponse<AdminCoinPackageDto>? Success, ApiError? Error)> UpdateAsync(Guid id, int priceVnd, int coinAmount);
        Task<(ApiResponse<AdminCoinPackageDto>? Success, ApiError? Error)> UpdateStatusAsync(Guid id, bool isActive);
        Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteAsync(Guid id);
    }
}
