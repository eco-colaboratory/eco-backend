using Domain.Abstraction;
using Domain.Enums;
using System;

namespace Domain.Entities
{
    /// <summary>
    /// One reward line belonging to a GiftCode. RefId is a polymorphic reference resolved by
    /// RewardType at the service layer (same approach as InventoryItem's separate nullable FK columns):
    /// RewardType=Currency -> RefId is null; Item -> ItemId; FlowerSeed -> FlowerTemplateId; Decor -> DecorId.
    /// </summary>
    public class GiftCodeReward : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid GiftCodeId { get; set; }
        public GiftCode GiftCode { get; set; } = null!;
        public RewardType RewardType { get; set; }
        public Guid? RefId { get; set; }
        public int Quantity { get; set; }
    }
}
