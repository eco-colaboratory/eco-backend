namespace Application.DTOs.Inventory
{
    public class InventoryDto
    {
        public List<InventoryItemDto> Items { get; set; } = new();
    }
}
