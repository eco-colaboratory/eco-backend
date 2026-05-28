namespace Application.DTOs.Synergy
{
    public class SynergyQueryParameters
    {
        public bool? IsDeleted { get; set; }
        public string? Search { get; set; }
        public string? SortBy { get; set; } // "name", etc.
        public bool SortDescending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}