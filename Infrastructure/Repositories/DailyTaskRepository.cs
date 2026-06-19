using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class DailyTaskRepository : IDailyTaskRepository
    {
        private readonly AppDbContext _db;

        public DailyTaskRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<DailyTaskDefinition>> GetActiveTaskDefinitionsAsync()
            => _db.DailyTaskDefinitions
                  .Where(t => t.IsActive && !t.IsDeleted)
                  .ToListAsync();

        public Task<DailyTaskDefinition?> GetDefinitionByIdAsync(Guid id)
            => _db.DailyTaskDefinitions
                  .FirstOrDefaultAsync(t => t.Id == id && t.IsActive && !t.IsDeleted);

        public Task<List<DailyTaskDefinition>> GetAllTaskDefinitionsAsync()
            => _db.DailyTaskDefinitions
                  .Where(t => !t.IsDeleted)
                  .ToListAsync();

        public Task<List<UserTaskProgress>> GetAllProgressForUserAsync(Guid userId)
            => _db.UserTaskProgresses
                  .Where(p => p.UserId == userId && !p.IsDeleted)
                  .ToListAsync();

        public Task<UserTaskProgress?> GetProgressAsync(Guid userId, Guid taskDefinitionId)
            => _db.UserTaskProgresses
                  .FirstOrDefaultAsync(p => p.UserId == userId
                      && p.TaskDefinitionId == taskDefinitionId
                      && !p.IsDeleted);

        public async Task AddProgressAsync(UserTaskProgress progress)
            => await _db.UserTaskProgresses.AddAsync(progress);

        public Task<int> CountCompletedFocusSessionsAsync(Guid userId, DateTime periodStart)
            => _db.FocusSessions
                  .CountAsync(fs => fs.UserId == userId
                      && fs.Status == FocusSessionStatus.COMPLETED
                      && fs.StartTime >= periodStart
                      && !fs.IsDeleted);

        public Task<User?> GetUserTrackedAsync(Guid userId)
            => _db.Users.FirstOrDefaultAsync(u => u.Id == userId);

        public Task SaveChangesAsync()
            => _db.SaveChangesAsync();
    }
}
