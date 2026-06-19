namespace Application.DTOs.DailyTask
{
    public class UpdateDailyTaskRewardRequest
    {
        public int RewardCurrency { get; set; }
        public int RewardXP { get; set; }
        public Guid? RewardItemId { get; set; }
        public int RewardItemQty { get; set; }
    }
}
