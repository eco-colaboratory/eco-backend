namespace Application.DTOs.DailyTask
{
    public class DailyTaskAdminDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? ActionSubtype { get; set; }
        public int Target { get; set; }
        public string Cycle { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int RewardCurrency { get; set; }
        public string? RewardItemId { get; set; }
        public int RewardItemQty { get; set; }
        public int RewardXP { get; set; }
    }
}
