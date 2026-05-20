using System;

namespace Application.DTOs.FlowerTemplate
{
    public class FlowerTemplateDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BasePrice { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public Guid? SynergyId { get; set; }
        public bool IsDeleted { get; set; }
    }
}
