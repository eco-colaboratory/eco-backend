namespace Application.DTOs.Shop
{
    public class ShopPurchaseRequest
    {
        public string ItemId { get; set; } = string.Empty;
        public int Quantity { get; set; } = 1;
    }
}
