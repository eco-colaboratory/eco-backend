using System;
using System.Collections.Generic;
using Domain.Abstraction;

namespace Domain.Entities
{
    public class UserInventory : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public int CurrentSlots { get; set; }
        public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
    }
}