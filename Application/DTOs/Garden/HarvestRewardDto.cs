namespace Application.DTOs.Garden
{
    public class HarvestRewardDto
    {
        public Guid PlotId { get; set; }
        public Guid HarvestedFlowerId { get; set; }
        public List<HarvestRewardItemDto> RewardItems { get; set; } = new();
        public int NewCurrencyTotal { get; set; }
        public int XpEarned { get; set; }
        public int NewUserXP { get; set; }
        public int NewUserLevel { get; set; }
    }
}
