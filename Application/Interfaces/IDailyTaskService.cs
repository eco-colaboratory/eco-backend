using Application.DTOs.DailyTask;
using Application.Helpers;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface IDailyTaskService
    {
        Task<ApiResponse<DailyTaskListResponse>> GetTasksAsync(string userId);
        Task<(ApiResponse<ClaimResultDto>? Success, ApiError? Error)> ClaimTaskAsync(string userId, Guid taskId);

        // Called by gameplay services (GardenService, etc.) right after an action succeeds,
        // so UserTaskProgress reflects real activity instead of relying on client-reported values.
        Task IncrementProgressAsync(Guid userId, TaskType type, string? actionSubtype, int amount);

        Task<(ApiResponse<bool>? Success, ApiError? Error)> RecordOnlineTimeAsync(string userId, int minutes);

        Task<ApiResponse<List<DailyTaskAdminDto>>> GetAdminTaskListAsync();
        Task<(ApiResponse<DailyTaskAdminDto>? Success, ApiError? Error)> UpdateTaskConfigAsync(Guid id, UpdateDailyTaskConfigRequest request);
    }
}
