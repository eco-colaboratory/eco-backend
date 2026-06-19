namespace Application.DTOs.DailyTask
{
    public class UpdateDailyTaskConfigRequest
    {
        public int Target { get; set; }
        public int RewardCurrency { get; set; }
        public int RewardXP { get; set; }
        public Guid? RewardItemId { get; set; }
        public int RewardItemQty { get; set; }
    }
}
