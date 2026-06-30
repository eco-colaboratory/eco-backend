namespace Application.DTOs.GameDownload
{
    public class GameDownloadErrorDto
    {
        public string Error { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int? RetryAfterSeconds { get; set; }
    }
}
