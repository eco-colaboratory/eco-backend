namespace Application.DTOs.ApiConfig
{
    public class AddApiConfigRequest
    {
        public string Name { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public int RefreshInterval { get; set; }
    }
}
