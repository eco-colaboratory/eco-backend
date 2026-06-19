using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces
{
    public interface IDailyTaskRepository
    {
        Task<List<DailyTaskDefinition>> GetActiveTaskDefinitionsAsync();

        // Admin use only — includes inactive rows. Never use in player-facing flows.
        Task<List<DailyTaskDefinition>> GetAllTaskDefinitionsAsync();
        Task<DailyTaskDefinition?> GetDefinitionByIdAsync(Guid id);
        Task<List<UserTaskProgress>> GetAllProgressForUserAsync(Guid userId);
        Task<UserTaskProgress?> GetProgressAsync(Guid userId, Guid taskDefinitionId);
        Task AddProgressAsync(UserTaskProgress progress);
        Task<int> CountCompletedFocusSessionsAsync(Guid userId, DateTime periodStart);
        Task<User?> GetUserTrackedAsync(Guid userId);
        Task SaveChangesAsync();
    }
}
