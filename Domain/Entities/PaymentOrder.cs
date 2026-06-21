using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities
{
    public class PaymentOrder : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public long OrderCode { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public Guid CoinPackageId { get; set; }
        public CoinPackage CoinPackage { get; set; } = null!;
        public int AmountVnd { get; set; }
        public PaymentOrderStatus Status { get; set; } = PaymentOrderStatus.Pending;
        public DateTime ExpiresAt { get; set; }
        public DateTime? PaidAt { get; set; }

        // Rate-limits the backup reconciliation check against PayOS's GET status API — see Phase 2 step 5.
        public DateTime? LastReconciliationAt { get; set; }
    }
}
