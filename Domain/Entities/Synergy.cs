using System;
using Domain.Abstraction;

namespace Domain.Entities
{
    public class Synergy : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public int XpPlus { get; set; }
        public int CooldownMinus { get; set; }
        public List<FlowerTemplate> FlowerTemplates { get; set; } = new List<FlowerTemplate>();
        public Synergy() { }
        public Synergy(string name, int xpPlus = 0, int cooldownMinus = 0)
        {
            Name = name;
            XpPlus = xpPlus;
            CooldownMinus = cooldownMinus;
        }
    }
}