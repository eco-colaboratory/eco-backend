namespace Application.DTOs.ApiConfig
{
    public class ApiConfigDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public int RefreshInterval { get; set; }
        public DateTime? LastSyncedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
