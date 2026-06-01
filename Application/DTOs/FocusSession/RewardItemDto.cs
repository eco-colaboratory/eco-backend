namespace Application.DTOs.FocusSession
{
    public class RewardItemDto
    {
        public Guid ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
