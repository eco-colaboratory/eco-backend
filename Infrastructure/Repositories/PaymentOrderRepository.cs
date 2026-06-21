using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PaymentOrderRepository : GenericRepository<PaymentOrder>, IPaymentOrderRepository
    {
        public PaymentOrderRepository(AppDbContext context) : base(context) { }

        public async Task<PaymentOrder?> GetByOrderCodeAsync(long orderCode, bool isTracking = false)
        {
            var query = _dbSet.Where(o => o.OrderCode == orderCode);
            if (!isTracking)
                query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<PaymentOrder>> GetReconciliationCandidatesAsync(DateTime recentExpiryCutoff)
            => await _dbSet
                .AsNoTracking()
                .Where(o => o.Status == PaymentOrderStatus.Pending
                    || (o.Status == PaymentOrderStatus.Expired && o.ExpiresAt >= recentExpiryCutoff))
                .ToListAsync();

        public async Task<int> TryTransitionToPaidAsync(long orderCode, DateTime paidAt)
            => await _dbSet
                .Where(o => o.OrderCode == orderCode
                    && (o.Status == PaymentOrderStatus.Pending || o.Status == PaymentOrderStatus.Expired))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(o => o.Status, PaymentOrderStatus.Paid)
                    .SetProperty(o => o.PaidAt, paidAt));

        public async Task<int> TryTransitionToCancelledAsync(long orderCode)
            => await _dbSet
                .Where(o => o.OrderCode == orderCode && o.Status == PaymentOrderStatus.Pending)
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, PaymentOrderStatus.Cancelled));

        public async Task<int> MarkExpiredPastDueAsync(DateTime now)
            => await _dbSet
                .Where(o => o.Status == PaymentOrderStatus.Pending && o.ExpiresAt < now)
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, PaymentOrderStatus.Expired));

        public async Task<int> TryClaimReconciliationAsync(long orderCode, DateTime now, DateTime rateLimitCutoff)
            => await _dbSet
                .Where(o => o.OrderCode == orderCode
                    && (o.LastReconciliationAt == null || o.LastReconciliationAt < rateLimitCutoff))
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.LastReconciliationAt, now));
    }
}
