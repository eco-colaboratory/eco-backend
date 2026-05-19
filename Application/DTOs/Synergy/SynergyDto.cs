using System;

namespace Application.DTOs.Synergy
{
    public class SynergyDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int XpPlus { get; set; }
        public int CooldownMinus { get; set; }
    }
}
