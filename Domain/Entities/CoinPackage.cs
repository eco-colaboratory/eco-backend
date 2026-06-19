using Domain.Abstraction;

namespace Domain.Entities
{
    public class CoinPackage : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int PriceVnd { get; set; }
        public int CoinAmount { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
