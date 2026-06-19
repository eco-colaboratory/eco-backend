namespace Application.DTOs.GameTip
{
    public class UpdateGameTipRequest
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
        public int? SortOrder { get; set; }
        public bool? IsActive { get; set; }
    }
}
