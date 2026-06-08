namespace Application.DTOs.DecoPlacement
{
    public class DecoPlacementDto
    {
        public Guid Id { get; set; }
        public Guid InventoryItemId { get; set; }
        public Guid? DecorId { get; set; }
        public string DecorName { get; set; } = string.Empty;
        public string DecorSlug { get; set; } = string.Empty;
        public string DecorImageUrl { get; set; } = string.Empty;
        public string SceneName { get; set; } = string.Empty;
        public float X { get; set; }
        public float Y { get; set; }
    }
}
