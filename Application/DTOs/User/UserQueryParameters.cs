namespace Application.DTOs.User
{
    public class UserQueryParameters
    {
        public bool? IsBanned { get; set; }
        public string? Search { get; set; }
        public string? SortBy { get; set; } // "level", "currency", "createdAt"
        public bool SortDescending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}