namespace Application.DTOs.Shop
{
    public class BuyItemRequest
    {
        public Guid? ItemId { get; set; }
        public Guid? FlowerTemplateId { get; set; }
        public Guid? DecorId { get; set; }
        public int Quantity { get; set; }
    }
}
