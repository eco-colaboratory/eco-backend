using System;
using System.Collections.Generic;
using Application.DTOs.FlowerTemplate;

namespace Application.DTOs.Synergy
{
    public class SynergyDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int XpPlus { get; set; }
        public int CooldownMinus { get; set; }
        public bool IsDeleted { get; set; }
        public List<FlowerTemplateDto> FlowerTemplates { get; set; } = new List<FlowerTemplateDto>();
    }
}
