using System;

namespace Application.DTOs.FlowerTemplate
{
    public class AddFlowerTemplateRequest
    {
        public string Name { get; set; } = string.Empty;
        public int BasePrice { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public Guid? SynergyId { get; set; }
    }
}
