using System;
using System.Collections.Generic;

namespace Application.DTOs.Synergy
{
    public class UpdateSynergyRequest
    {
        public string? Name { get; set; }
        public int? XpPlus { get; set; }
        public int? CooldownMinus { get; set; }
        public List<Guid>? FlowerTemplateIds { get; set; }
    }
}