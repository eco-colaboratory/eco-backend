using System;
using Domain.Abstraction;

namespace Domain.Entities
{
    public class PlantedFlower : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid FlowerTemplateId { get; set; }
        public FlowerTemplate FlowerTemplate { get; set; } = null!;
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public int CurrentXp { get; set; }
        public DateTime? LastWateredAt { get; set; }
        public DateTime? LastFertilizedAt { get; set; }
        public DateTime? LastPesticideAt { get; set; }
        public DateTime PlantedAt { get; set; } = DateTime.UtcNow;
        public Guid PlotId { get; set; }
        public Plot Plot { get; set; } = null!;
    }
}