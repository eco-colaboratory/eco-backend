using System;
using Domain.Abstraction;

namespace Domain.Entities
{
    public class InventoryItem : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid InventoryId { get; set; }
        public UserInventory Inventory { get; set; } = null!;
        public Guid? FlowerTemplateId { get; set; }
        public FlowerTemplate? FlowerTemplate { get; set; }
        public Guid? ItemId { get; set; }
        public Item? Item { get; set; }
        public Guid? DecorId { get; set; }
        public Decor? Decor { get; set; }
        public int Quantity { get; set; }
    }
}