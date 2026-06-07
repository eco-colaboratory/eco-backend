namespace Domain.Entities
{
    public class UserDecoPlacement
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid InventoryItemId { get; set; }
        public InventoryItem InventoryItem { get; set; } = null!;
        public string SceneName { get; set; } = string.Empty;
        public float PositionX { get; set; }
        public float PositionY { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
