using System;

namespace Application.DTOs.FlowerTemplate
{
    public class UpdateFlowerTemplateRequest
    {
        public string? Name { get; set; }
        public int? BasePrice { get; set; }
        public string? ImageUrl { get; set; }
        public Guid? SynergyId { get; set; }
        public bool UpdateSynergyIdToNull { get; set; }
    }
}
