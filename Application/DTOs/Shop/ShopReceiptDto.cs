using System.Collections.Generic;

namespace Application.DTOs.Shop
{
    public class ShopReceiptDto
    {
        public string ItemName { get; set; } = string.Empty;
        public int QuantityAdded { get; set; }
        public int TotalQuantity { get; set; }
        public int RemainingCurrency { get; set; }
        public List<int>? OwnedCharacters { get; set; }
    }
}
