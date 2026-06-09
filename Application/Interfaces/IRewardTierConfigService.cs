using Application.DTOs.FocusSession;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IRewardTierConfigService
    {
        Task<List<RewardTierConfigDto>> GetAllAsync();
        Task<(ApiResponse<RewardTierConfigDto>? Success, ApiError? Error)> UpdateAsync(Guid id, UpdateRewardTierRequest request);
    }
}
