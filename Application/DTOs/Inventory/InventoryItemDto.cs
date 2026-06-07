namespace Application.DTOs.Inventory
{
    public class InventoryItemDto
    {
        public Guid Id { get; set; }
        public int Quantity { get; set; }
        public Guid? ItemId { get; set; }
        public Guid? FlowerTemplateId { get; set; }
        public Guid? DecorId { get; set; }
        public string? ItemName { get; set; }
        public string? FlowerTemplateName { get; set; }
        public string? DecorName { get; set; }
        public string? DecorSlug { get; set; }
    }
}
