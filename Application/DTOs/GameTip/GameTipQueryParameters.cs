namespace Application.DTOs.GameTip
{
    public class GameTipQueryParameters
    {
        public bool? IsActive { get; set; }
        public bool? IsDeleted { get; set; }
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
