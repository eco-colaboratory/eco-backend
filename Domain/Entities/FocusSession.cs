using System;
using Domain.Abstraction;
using Domain.Enums;

namespace Domain.Entities
{
    public class FocusSession : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        public int TargetDuration { get; set; } //in minutes
        public int Strikes { get; set; } = 0;
        public FocusSessionStatus Status { get; set; } = FocusSessionStatus.IN_PROGRESS;
    }
}