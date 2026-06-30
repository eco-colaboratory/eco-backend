using Application.DTOs.GameDownload;

namespace Application.Interfaces
{
    public interface IGameDownloadService
    {
        Task<(GameDownloadResponseDto? Response, GameDownloadErrorDto? Error)> IssueDownloadTokenAsync(string clientIp);
        Task<bool> ValidateAndConsumeTokenAsync(string token);
        string GetFileUrl();
    }
}
