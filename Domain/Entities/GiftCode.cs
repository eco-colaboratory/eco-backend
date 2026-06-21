using Domain.Abstraction;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class GiftCode : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public int? UsageLimit { get; set; }

        [ConcurrencyCheck]
        public int TimesUsed { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public List<GiftCodeReward> Rewards { get; set; } = new();
    }
}
