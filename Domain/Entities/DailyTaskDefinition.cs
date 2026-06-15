using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities
{
    public class DailyTaskDefinition : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskType Type { get; set; }
        public string? ActionSubtype { get; set; }
        public int Target { get; set; }
        public TaskCycle Cycle { get; set; }
        public int RewardCurrency { get; set; }
        public Guid? RewardItemId { get; set; }
        public int RewardItemQty { get; set; }
        public int RewardXP { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<UserTaskProgress> UserProgresses { get; set; } = new List<UserTaskProgress>();
    }
}
