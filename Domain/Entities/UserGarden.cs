using System;
using Domain.Abstraction;

namespace Domain.Entities
{
    public class UserGarden : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public string GardenName { get; set; } = string.Empty;
        public List<Plot> Plots { get; set; } = new List<Plot>();
    }
}