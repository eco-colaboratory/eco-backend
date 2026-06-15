namespace Application.DTOs.DailyTask
{
    public class TaskProgressDto
    {
        public string TaskId { get; set; } = string.Empty;
        public int Progress { get; set; }
        public bool Claimed { get; set; }
        public long PeriodStart { get; set; }
    }
}
