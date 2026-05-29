using Application.DTOs.FocusSession;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IFocusSessionService
    {
        Task<(ApiResponse<FocusSessionDto>? Success, ApiError? Error)> CreateAsync(string userId, CreateFocusSessionRequest request);
        Task<(ApiResponse<FocusSessionDto>? Success, ApiError? Error)> CompleteAsync(string userId, string sessionId, UpdateFocusSessionRequest request);
        Task<(ApiResponse<FocusSessionDto>? Success, ApiError? Error)> FailAsync(string userId, string sessionId, UpdateFocusSessionRequest request);
    }
}
