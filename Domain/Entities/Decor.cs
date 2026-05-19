using Domain.Abstraction;

namespace Domain.Entities
{
    public class Decor : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public int Price { get; set; }
        public Guid? ImageId { get; set; }
        public Image? Image { get; set; }
        public List<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
    }
}