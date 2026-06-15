using Domain.Abstraction;

namespace Domain.Entities
{
    public class UserTaskProgress : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public Guid TaskDefinitionId { get; set; }
        public DailyTaskDefinition TaskDefinition { get; set; } = null!;
        public int Progress { get; set; }
        public bool Claimed { get; set; }
        public DateTime PeriodStart { get; set; }
    }
}
