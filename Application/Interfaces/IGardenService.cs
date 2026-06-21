using Application.DTOs.Garden;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IGardenService
    {
        Task<(ApiResponse<GardenStateDto>? Success, ApiError? Error)> GetOrCreateGardenAsync(string userId);
        Task<(ApiResponse<PlotDto>? Success, ApiError? Error)> PlantFlowerAsync(string userId, string plotId, PlantRequest request);
        Task<(ApiResponse<CareResponseDto>? Success, ApiError? Error)> CareForFlowerAsync(string userId, string plotId, CareRequest request);
        Task<(ApiResponse<HarvestRewardDto>? Success, ApiError? Error)> HarvestFlowerAsync(string userId, string plotId);
        Task<(ApiResponse<DigUpRewardDto>? Success, ApiError? Error)> DigUpFlowerAsync(string userId, string plotId);
    }
}
