using Domain.Abstraction;

namespace Domain.Entities
{
    public class FlowerTemplate : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public int BasePrice { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public Guid? SynergyId { get; set; }
        public Synergy? Synergy { get; set; }
        
        public bool IsActive { get; set; } = true;
        public List<PlantedFlower> PlantedFlowers { get; set; } = new List<PlantedFlower>();
        public List<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

        public FlowerTemplate() { } 
        public FlowerTemplate(string name, int basePrice, string imageUrl, Guid? synergyId = null)
        {
            Name = name;
            BasePrice = basePrice;
            ImageUrl = imageUrl;
            SynergyId = synergyId;
        }
    }
}
