namespace Domain.Entities
{
    public class RewardTierConfig
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int MinMinutes { get; set; }
        public int WateringCanQty { get; set; }
        public int FertilizerQty { get; set; }
    }
}
