using Domain.Abstraction;

namespace Domain.Entities
{
    public class Decor : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public int Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        //public Guid? ImageId { get; set; }
        //public Image? Image { get; set; }
        public List<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();

        public Decor() { }
        public Decor(string name, int price, string imageUrl)
        {
            Name = name;
            Price = price;
            ImageUrl = imageUrl;
        }
    }
}