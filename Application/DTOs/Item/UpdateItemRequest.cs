using Domain.Enums;

namespace Application.DTOs.Item
{
    public class UpdateItemRequest
    {
        public string? Name { get; set; }
        public int? Price { get; set; }
        public string? ImageUrl { get; set; }
        public int? CooldownTime { get; set; }
        public ItemType? Type { get; set; }
        public int? ReceivedExp { get; set; }
    }
}