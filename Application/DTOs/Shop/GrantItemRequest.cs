namespace Application.DTOs.Shop
{
    public class GrantItemRequest
    {
        public Guid TargetUserId { get; set; }
        public Guid? ItemId { get; set; }
        public Guid? FlowerTemplateId { get; set; }
        public int Quantity { get; set; }
    }
}
