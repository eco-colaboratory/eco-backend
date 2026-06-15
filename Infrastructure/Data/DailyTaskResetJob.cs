using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Application.Services;

namespace Infrastructure.Data
{
    // Supplementary safety-net cron: resets stale task progress rows at midnight UTC (= 7AM UTC+7).
    // Primary reset is lazy, inline in DailyTaskService.GetTasksAsync — this job cleans leftover rows.
    public class DailyTaskResetJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DailyTaskResetJob> _logger;

        public DailyTaskResetJob(IServiceScopeFactory scopeFactory, ILogger<DailyTaskResetJob> logger)
        {
            _scopeFactory = scopeFactory;
            _logger       = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var delay = TimeUntilNextMidnightUtc();
                _logger.LogInformation("DailyTaskResetJob: next run in {minutes:F0} minutes.", delay.TotalMinutes);
                await Task.Delay(delay, stoppingToken);
                if (stoppingToken.IsCancellationRequested) break;
                await ResetStaleProgressAsync();
            }
        }

        private static TimeSpan TimeUntilNextMidnightUtc()
        {
            var now         = DateTime.UtcNow;
            var nextMidnight = now.Date.AddDays(1);
            return nextMidnight - now;
        }

        private async Task ResetStaleProgressAsync()
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var now = DateTime.UtcNow;

                var dailyPeriod  = DailyTaskService.GetCurrentPeriodStart(TaskCycle.DAILY, now);
                var weeklyPeriod = DailyTaskService.GetCurrentPeriodStart(TaskCycle.WEEKLY, now);

                var staleDaily = await db.UserTaskProgresses
                    .Include(p => p.TaskDefinition)
                    .Where(p => !p.IsDeleted
                        && p.TaskDefinition.Cycle == TaskCycle.DAILY
                        && p.PeriodStart < dailyPeriod)
                    .ToListAsync();

                var staleWeekly = await db.UserTaskProgresses
                    .Include(p => p.TaskDefinition)
                    .Where(p => !p.IsDeleted
                        && p.TaskDefinition.Cycle == TaskCycle.WEEKLY
                        && p.PeriodStart < weeklyPeriod)
                    .ToListAsync();

                foreach (var p in staleDaily)
                {
                    p.Progress    = 0;
                    p.Claimed     = false;
                    p.PeriodStart = dailyPeriod;
                }
                foreach (var p in staleWeekly)
                {
                    p.Progress    = 0;
                    p.Claimed     = false;
                    p.PeriodStart = weeklyPeriod;
                }

                await db.SaveChangesAsync();
                _logger.LogInformation(
                    "DailyTaskResetJob: reset {d} daily + {w} weekly progress rows.",
                    staleDaily.Count, staleWeekly.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DailyTaskResetJob: error during reset.");
            }
        }
    }
}
