using Domain.Abstraction;
using System;

namespace Domain.Entities
{
    public class UserGiftCodeRedemption : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public Guid GiftCodeId { get; set; }
        public DateTime RedeemedAt { get; set; }
    }
}
