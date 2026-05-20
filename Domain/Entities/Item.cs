using System;
using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities
{
    public class Item : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public int Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CooldownTime { get; set; }
        public ItemType Type { get; set; }
        public int ReceivedExp { get; set; }
        public List<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
    }
}