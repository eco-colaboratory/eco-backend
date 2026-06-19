using Application.DTOs.DailyTask;
using Application.Helpers;
using Application.Interfaces;
using Domain.Enums;
using Domain.Repositories;

namespace Application.Services
{
    public class DailyTaskService : IDailyTaskService
    {
        private readonly IDailyTaskRepository _taskRepo;
        private readonly IUnitOfWork _unitOfWork;

        public DailyTaskService(IDailyTaskRepository taskRepo, IUnitOfWork unitOfWork)
        {
            _taskRepo  = taskRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<DailyTaskListResponse>> GetTasksAsync(string userId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return ApiResponse<DailyTaskListResponse>.Create(new DailyTaskListResponse(), "Invalid user ID");

            var tasks      = await _taskRepo.GetActiveTaskDefinitionsAsync();
            var progresses = await _taskRepo.GetAllProgressForUserAsync(userGuid);
            var progressMap = progresses.ToDictionary(p => p.TaskDefinitionId);
            var now         = DateTime.UtcNow;

            foreach (var task in tasks)
            {
                var periodStart = GetCurrentPeriodStart(task.Cycle, now);
                await GetOrCreateProgressAsync(progressMap, userGuid, task, periodStart);
            }

            try { await _taskRepo.SaveChangesAsync(); }
            catch { /* concurrent first-login race — harmless, second request will find the row */ }

            var taskDtos = tasks.Select(MapToDto).ToList();
            var progressDtos = tasks
                .Select(t => progressMap.TryGetValue(t.Id, out var p) ? MapProgressToDto(t.Id, p) : null)
                .Where(d => d != null)
                .Select(d => d!)
                .ToList();

            return ApiResponse<DailyTaskListResponse>.Create(new DailyTaskListResponse
            {
                Tasks       = taskDtos,
                Progress    = progressDtos,
                ServerTimeUtc = new DateTimeOffset(now).ToUnixTimeSeconds(),
            });
        }

        public async Task<(ApiResponse<ClaimResultDto>? Success, ApiError? Error)> ClaimTaskAsync(string userId, Guid taskId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, "Invalid user ID"));

            var taskDef = await _taskRepo.GetDefinitionByIdAsync(taskId);
            if (taskDef == null)
                return (null, ApiError.Create(404, "Task not found"));

            var progress = await _taskRepo.GetProgressAsync(userGuid, taskId);
            if (progress == null)
                return (null, ApiError.Create(400, "No progress record found. Call GET /api/daily-tasks first."));

            if (progress.Claimed)
                return (null, ApiError.Create(409, "Task already claimed"));

            var currentPeriodStart = GetCurrentPeriodStart(taskDef.Cycle, DateTime.UtcNow);
            if (progress.PeriodStart.Date != currentPeriodStart.Date)
                return (null, ApiError.Create(400, "period_expired"));

            var validatedProgress = progress.Progress;
            if (taskDef.Type == TaskType.FOCUS_SESSION)
            {
                validatedProgress = await _taskRepo.CountCompletedFocusSessionsAsync(userGuid, currentPeriodStart);
            }
            // GARDEN_CARE / HARVEST / ONLINE_TIME are incremented server-side as the
            // matching actions happen — see IncrementProgressAsync / RecordOnlineTimeAsync.

            if (validatedProgress < taskDef.Target)
                return (null, ApiError.Create(400, "Insufficient progress to claim this task"));

            var user = await _taskRepo.GetUserTrackedAsync(userGuid);
            if (user == null)
                return (null, ApiError.Create(404, "User not found"));

            await _unitOfWork.BeginTransactionAsync();

            user.Currency   += taskDef.RewardCurrency;
            user.CurrentXP  += taskDef.RewardXP;
            user.Level       = LevelHelper.ComputeLevel(user.CurrentXP);
            progress.Claimed = true;

            // TODO: item reward via GrantItemInTransactionAsync when RewardItemId is set (EXE2 seeds have no item rewards)

            var (_, hasConcurrencyConflict) = await _unitOfWork.TryCommitAsync();
            if (hasConcurrencyConflict)
                return (null, ApiError.Create(409, "Conflict — please retry"));

            return (ApiResponse<ClaimResultDto>.Create(new ClaimResultDto
            {
                NewCurrencyTotal = user.Currency,
                NewUserXP        = user.CurrentXP,
                NewUserLevel     = user.Level,
                RewardItemId     = taskDef.RewardItemId?.ToString(),
                RewardItemQty    = taskDef.RewardItemId.HasValue ? taskDef.RewardItemQty : 0,
            }), null);
        }

        public async Task IncrementProgressAsync(Guid userId, TaskType type, string? actionSubtype, int amount)
        {
            var now = DateTime.UtcNow;
            var tasks = await _taskRepo.GetActiveTaskDefinitionsAsync();
            var matching = tasks.Where(t => t.Type == type
                && (string.IsNullOrEmpty(t.ActionSubtype) || string.Equals(t.ActionSubtype, actionSubtype, StringComparison.OrdinalIgnoreCase)))
                .ToList();
            if (matching.Count == 0)
                return;

            var progresses = await _taskRepo.GetAllProgressForUserAsync(userId);
            var progressMap = progresses.ToDictionary(p => p.TaskDefinitionId);

            foreach (var task in matching)
            {
                var periodStart = GetCurrentPeriodStart(task.Cycle, now);
                var progress = await GetOrCreateProgressAsync(progressMap, userId, task, periodStart);
                if (progress.Claimed)
                    continue;
                progress.Progress = Math.Min(progress.Progress + amount, task.Target);
            }

            await _taskRepo.SaveChangesAsync();
        }

        // Shared by GetTasksAsync (bulk, all tasks) and IncrementProgressAsync (targeted):
        // returns the user's progress row for this task in the current period, creating or
        // resetting it as needed. progressMap is mutated so repeated lookups stay in-memory.
        private async Task<Domain.Entities.UserTaskProgress> GetOrCreateProgressAsync(
            Dictionary<Guid, Domain.Entities.UserTaskProgress> progressMap,
            Guid userId,
            Domain.Entities.DailyTaskDefinition task,
            DateTime periodStart)
        {
            if (progressMap.TryGetValue(task.Id, out var prog))
            {
                if (prog.PeriodStart < periodStart)
                {
                    prog.Progress    = 0;
                    prog.Claimed     = false;
                    prog.PeriodStart = periodStart;
                }
                return prog;
            }

            prog = new Domain.Entities.UserTaskProgress
            {
                UserId           = userId,
                TaskDefinitionId = task.Id,
                Progress         = 0,
                Claimed          = false,
                PeriodStart      = periodStart,
            };
            await _taskRepo.AddProgressAsync(prog);
            progressMap[task.Id] = prog;
            return prog;
        }

        public async Task<(ApiResponse<bool>? Success, ApiError? Error)> RecordOnlineTimeAsync(string userId, int minutes)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, "Invalid user ID"));
            if (minutes <= 0 || minutes > 5)
                return (null, ApiError.Create(400, "Invalid minutes value"));

            await IncrementProgressAsync(userGuid, TaskType.ONLINE_TIME, null, minutes);
            return (ApiResponse<bool>.Create(true), null);
        }

        public async Task<ApiResponse<List<DailyTaskAdminDto>>> GetAdminTaskListAsync()
        {
            var tasks = await _taskRepo.GetAllTaskDefinitionsAsync();
            return ApiResponse<List<DailyTaskAdminDto>>.Create(tasks.Select(MapToAdminDto).ToList());
        }

        public async Task<(ApiResponse<DailyTaskAdminDto>? Success, ApiError? Error)> UpdateTaskConfigAsync(Guid id, UpdateDailyTaskConfigRequest request)
        {
            var tasks = await _taskRepo.GetAllTaskDefinitionsAsync();
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return (null, ApiError.Create(404, Constant.Error.DailyTaskNotFound));

            if (request.RewardItemId.HasValue)
            {
                var item = await _unitOfWork.Items.GetByIdAsync(request.RewardItemId.Value);
                if (item == null)
                    return (null, ApiError.Create(400, Constant.Error.RewardItemIdNotFound));
                if (request.RewardItemQty <= 0)
                    return (null, ApiError.Create(400, Constant.Error.RewardItemQtyMustBePositiveWhenItemSet));
            }

            task.Target          = request.Target;
            task.RewardCurrency  = request.RewardCurrency;
            task.RewardXP        = request.RewardXP;
            task.RewardItemId    = request.RewardItemId;
            task.RewardItemQty   = request.RewardItemId.HasValue ? request.RewardItemQty : 0;

            await _taskRepo.SaveChangesAsync();

            return (ApiResponse<DailyTaskAdminDto>.Create(MapToAdminDto(task)), null);
        }

        // 7AM UTC+7 = midnight UTC. Daily period start = today midnight UTC.
        // Weekly period start = Monday midnight UTC of current week.
        public static DateTime GetCurrentPeriodStart(TaskCycle cycle, DateTime utcNow)
        {
            var today = utcNow.Date;
            if (cycle == TaskCycle.DAILY)
                return today;
            var daysToMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            return today.AddDays(-daysToMonday);
        }

        private static DailyTaskDto MapToDto(Domain.Entities.DailyTaskDefinition t) => new()
        {
            Id              = t.Id.ToString(),
            Title           = t.Title,
            Description     = t.Description,
            Type            = t.Type.ToString(),
            ActionSubtype   = t.ActionSubtype,
            Target          = t.Target,
            Cycle           = t.Cycle.ToString(),
            RewardCurrency  = t.RewardCurrency,
            RewardItemId    = t.RewardItemId?.ToString(),
            RewardItemQty   = t.RewardItemQty,
            RewardXP        = t.RewardXP,
        };

        private static DailyTaskAdminDto MapToAdminDto(Domain.Entities.DailyTaskDefinition t) => new()
        {
            Id              = t.Id.ToString(),
            Title           = t.Title,
            Description     = t.Description,
            Type            = t.Type.ToString(),
            ActionSubtype   = t.ActionSubtype,
            Target          = t.Target,
            Cycle           = t.Cycle.ToString(),
            IsActive        = t.IsActive,
            RewardCurrency  = t.RewardCurrency,
            RewardItemId    = t.RewardItemId?.ToString(),
            RewardItemQty   = t.RewardItemQty,
            RewardXP        = t.RewardXP,
        };

        private static TaskProgressDto MapProgressToDto(Guid taskId, Domain.Entities.UserTaskProgress p) => new()
        {
            TaskId      = taskId.ToString(),
            Progress    = p.Progress,
            Claimed     = p.Claimed,
            PeriodStart = new DateTimeOffset(p.PeriodStart, TimeSpan.Zero).ToUnixTimeSeconds(),
        };
    }
}
