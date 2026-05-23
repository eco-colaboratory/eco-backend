using Application.DTOs.ApiConfig;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IApiConfigService
    {
        Task<(ApiResponse<ApiConfigDto>? Success, ApiError? Error)> AddApiConfigAsync(AddApiConfigRequest request);
    }
}
