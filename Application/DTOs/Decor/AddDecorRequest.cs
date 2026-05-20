namespace Application.DTOs.Decor
{
    public class AddDecorRequest
    {
        public string Name { get; set; } = string.Empty;
        public int Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
