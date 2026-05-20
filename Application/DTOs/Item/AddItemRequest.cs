using Domain.Enums;

namespace Application.DTOs.Item
{
    public class AddItemRequest
    {
        public string Name { get; set; } = string.Empty;
        public int Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CooldownTime { get; set; }
        public ItemType Type { get; set; }
        public int ReceivedExp { get; set; }
    }
}
