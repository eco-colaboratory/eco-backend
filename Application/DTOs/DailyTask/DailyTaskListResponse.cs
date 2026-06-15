namespace Application.DTOs.DailyTask
{
    public class DailyTaskListResponse
    {
        public List<DailyTaskDto> Tasks { get; set; } = new();
        public List<TaskProgressDto> Progress { get; set; } = new();
        public long ServerTimeUtc { get; set; }
    }
}
