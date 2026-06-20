using Domain.Entities;

namespace Domain.Repositories
{
    public interface IPaymentOrderRepository : IGenericRepository<PaymentOrder>
    {
        Task<PaymentOrder?> GetByOrderCodeAsync(long orderCode, bool isTracking = false);

        /// <summary>Pending orders, plus orders that expired within the grace window — candidates for the backup reconciliation sweep.</summary>
        Task<List<PaymentOrder>> GetReconciliationCandidatesAsync(DateTime recentExpiryCutoff);

        /// <summary>
        /// Atomic conditional UPDATE (no load step) guarded by Status IN (Pending, Expired).
        /// Returns the affected-row count — 0 means a duplicate/retried call found no eligible row (already Paid).
        /// </summary>
        Task<int> TryTransitionToPaidAsync(long orderCode, DateTime paidAt);

        /// <summary>Atomic conditional UPDATE guarded by Status == Pending. Returns the affected-row count.</summary>
        Task<int> TryTransitionToCancelledAsync(long orderCode);

        /// <summary>Bulk-expires Pending orders whose ExpiresAt has passed. Returns the number of rows expired.</summary>
        Task<int> MarkExpiredPastDueAsync(DateTime now);

        /// <summary>
        /// Atomic conditional UPDATE that stamps LastReconciliationAt = now, guarded by
        /// (LastReconciliationAt IS NULL OR LastReconciliationAt &lt; rateLimitCutoff). Returns the affected-row
        /// count — 0 means another in-flight check already claimed this order's reconciliation window, so the
        /// caller should skip the PayOS API call rather than race it.
        /// </summary>
        Task<int> TryClaimReconciliationAsync(long orderCode, DateTime now, DateTime rateLimitCutoff);
    }
}
