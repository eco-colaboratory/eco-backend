namespace Application.Configuration
{
    public class OpenWeatherSettings
    {
        public string ApiUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public int CacheTtlSeconds { get; set; } = 600;
    }
}
