using Application.DTOs.DecoPlacement;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IDecoPlacementService
    {
        Task<(ApiResponse<DecoPlacementDto>? Success, ApiError? Error)> PlaceAsync(string userId, PlaceDecoRequest request);
        Task<(ApiResponse<List<DecoPlacementDto>>? Success, ApiError? Error)> GetBySceneAsync(string userId, string sceneName);
        Task<(ApiResponse<string>? Success, ApiError? Error)> BatchMoveAsync(string userId, BatchMoveDecoRequest request);
        Task<(ApiResponse<string>? Success, ApiError? Error)> RecallAsync(string userId, Guid placementId);
    }
}
