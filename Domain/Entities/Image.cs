namespace Domain.Entities
{
    public class Image
    {
        public Guid Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public string PublicId { get; set; } = string.Empty;
        public Guid? DecorId { get; set; }
        public Decor? Decor { get; set; }
    }
}
