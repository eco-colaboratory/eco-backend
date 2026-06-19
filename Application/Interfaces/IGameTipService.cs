using Application.DTOs.GameTip;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IGameTipService
    {
        Task<(ApiResponse<IEnumerable<GameTipDto>>? Success, ApiError? Error)> GetAllAsync(GameTipQueryParameters queryParams);
        Task<(ApiResponse<GameTipDto>? Success, ApiError? Error)> GetByIdAsync(string id);
        Task<(ApiResponse<GameTipDto>? Success, ApiError? Error)> AddAsync(AddGameTipRequest request);
        Task<(ApiResponse<GameTipDto>? Success, ApiError? Error)> UpdateAsync(string id, UpdateGameTipRequest request);
        Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteAsync(string id);
    }
}
