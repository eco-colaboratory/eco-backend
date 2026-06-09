namespace Application.DTOs.FocusSession
{
    public class RewardTierConfigDto
    {
        public Guid Id { get; set; }
        public int MinMinutes { get; set; }
        public int WateringCanQty { get; set; }
        public int FertilizerQty { get; set; }
    }
}
