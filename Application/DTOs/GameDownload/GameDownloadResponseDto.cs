namespace Application.DTOs.GameDownload
{
    public class GameDownloadResponseDto
    {
        public string DownloadUrl { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string FileName { get; set; } = string.Empty;
        public int FileSizeMb { get; set; }
    }
}
