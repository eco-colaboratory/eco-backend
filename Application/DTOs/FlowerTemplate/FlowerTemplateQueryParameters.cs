using System;

namespace Application.DTOs.FlowerTemplate
{
    public class FlowerTemplateQueryParameters
    {
        //public Guid? SynergyId { get; set; }
        public bool? IsDeleted { get; set; } // Null: Get ALL, True: Only deleted, False: Only active
        public string? Search { get; set; }
        public string? SortBy { get; set; } // "name", "baseprice"
        public bool SortDescending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
