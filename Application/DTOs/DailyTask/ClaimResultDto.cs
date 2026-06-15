namespace Application.DTOs.DailyTask
{
    public class ClaimResultDto
    {
        public int NewCurrencyTotal { get; set; }
        public int NewUserXP { get; set; }
        public int NewUserLevel { get; set; }
        public string? RewardItemId { get; set; }
        public int RewardItemQty { get; set; }
    }
}
