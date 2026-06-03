namespace Application.DTOs.FocusSession
{
    public class FocusSessionDto
    {
        public Guid Id { get; set; }
        public DateTime StartTime { get; set; }
        public int TargetDuration { get; set; }
        public int Strikes { get; set; }
        public string Status { get; set; } = string.Empty;
        // Populated manually in CompleteAsync — not mapped by AutoMapper
        public List<RewardItemDto> RewardItems { get; set; } = [];
    }
}
