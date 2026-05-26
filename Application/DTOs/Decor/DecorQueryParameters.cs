namespace Application.DTOs.Decor
{
    public class DecorQueryParameters
    {
        public bool? IsDeleted { get; set; } // Null: Get ALL, True: Only deleted, False: Only active
        public string? Search { get; set; }
        public string? SortBy { get; set; } // "name", "price"
        public bool SortDescending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
