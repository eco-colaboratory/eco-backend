using Application.DTOs.DailyTask;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IDailyTaskService
    {
        Task<ApiResponse<DailyTaskListResponse>> GetTasksAsync(string userId);
        Task<(ApiResponse<ClaimResultDto>? Success, ApiError? Error)> ClaimTaskAsync(string userId, Guid taskId);
    }
}
