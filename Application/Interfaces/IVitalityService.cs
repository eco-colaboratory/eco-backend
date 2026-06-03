using Application.DTOs.Vitality;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IVitalityService
    {
        Task<(ApiResponse<VitalityStatusDto>? Success, ApiError? Error)> GetStatusAsync(string userId);
        Task<(ApiResponse<VitalityClaimResultDto>? Success, ApiError? Error)> ClaimAsync(string userId);
    }
}
