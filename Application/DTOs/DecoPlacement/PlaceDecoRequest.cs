namespace Application.DTOs.DecoPlacement
{
    public class PlaceDecoRequest
    {
        public Guid InventoryItemId { get; set; }
        public string SceneName { get; set; } = string.Empty;
        public float X { get; set; }
        public float Y { get; set; }
    }
}
