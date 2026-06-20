using Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data
{
    // Required safety net (see plan.md Phase 2 step 5b): a player who pays and immediately
    // backgrounds/closes the web tab before any status poll can fire would otherwise have their
    // order stuck Pending forever — this sweep is the only thing that can still resolve it to Paid.
    public class PaymentReconciliationJob : BackgroundService
    {
        private static readonly TimeSpan SweepInterval = TimeSpan.FromMinutes(2);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PaymentReconciliationJob> _logger;

        public PaymentReconciliationJob(IServiceScopeFactory scopeFactory, ILogger<PaymentReconciliationJob> logger)
        {
            _scopeFactory = scopeFactory;
            _logger       = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await RunSweepAsync();
                await Task.Delay(SweepInterval, stoppingToken);
            }
        }

        private async Task RunSweepAsync()
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var paymentService = scope.ServiceProvider.GetRequiredService<IPaymentService>();
                await paymentService.RunReconciliationSweepAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PaymentReconciliationJob: sweep failed.");
            }
        }
    }
}
