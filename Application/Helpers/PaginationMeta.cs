namespace Application.Helpers
{
    public class PaginationMeta
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }

        public PaginationMeta(int totalItems, int pageSize, int currentPage)
        {
            TotalItems = totalItems;
            PageSize = pageSize;
            CurrentPage = currentPage;
            TotalPages = (int)System.Math.Ceiling(totalItems / (double)pageSize);
        }
    }
}