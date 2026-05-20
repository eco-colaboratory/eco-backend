using System;
using System.Collections.Generic;

namespace Application.DTOs.Synergy
{
    public class AddSynergyRequest
    {
        public string Name { get; set; } = string.Empty;
        public int XpPlus { get; set; }
        public int CooldownMinus { get; set; }
        public List<Guid> FlowerTemplateIds { get; set; } = new List<Guid>();
    }
}
