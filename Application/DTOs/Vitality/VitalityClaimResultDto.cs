namespace Application.DTOs.Vitality
{
    public class VitalityClaimResultDto
    {
        public string RewardType { get; set; } = string.Empty;
        public int RewardAmount { get; set; }
        public string? RewardItemName { get; set; }
        public int NewCurrencyTotal { get; set; }
        public int NewUserXP { get; set; }
        public int NewUserLevel { get; set; }
    }
}
