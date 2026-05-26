using Domain.Enums;

namespace Application.DTOs.Item
{
    public class ItemQueryParameters
    {
        public bool? IsDeleted { get; set; }
        public ItemType? Type { get; set; }
        public string? Search { get; set; }
        public string? SortBy { get; set; } // "name", "price"
        public bool SortDescending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
