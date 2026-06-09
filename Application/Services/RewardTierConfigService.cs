using Application.DTOs.FocusSession;
using Application.Helpers;
using Application.Interfaces;
using Domain.Repositories;

namespace Application.Services
{
    public class RewardTierConfigService : IRewardTierConfigService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RewardTierConfigService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<RewardTierConfigDto>> GetAllAsync()
        {
            var tiers = await _unitOfWork.RewardTierConfigs.GetAllSortedAsync();
            return tiers.Select(t => new RewardTierConfigDto
            {
                Id = t.Id,
                MinMinutes = t.MinMinutes,
                WateringCanQty = t.WateringCanQty,
                FertilizerQty = t.FertilizerQty
            }).ToList();
        }

        public async Task<(ApiResponse<RewardTierConfigDto>? Success, ApiError? Error)> UpdateAsync(Guid id, UpdateRewardTierRequest request)
        {
            var tier = await _unitOfWork.RewardTierConfigs.GetByIdAsync(id);
            if (tier == null)
                return (null, ApiError.Create(404, "Reward tier not found."));

            tier.MinMinutes = request.MinMinutes;
            tier.WateringCanQty = request.WateringCanQty;
            tier.FertilizerQty = request.FertilizerQty;
            _unitOfWork.RewardTierConfigs.Update(tier);
            await _unitOfWork.CommitAsync();

            return (ApiResponse<RewardTierConfigDto>.Create(new RewardTierConfigDto
            {
                Id = tier.Id,
                MinMinutes = tier.MinMinutes,
                WateringCanQty = tier.WateringCanQty,
                FertilizerQty = tier.FertilizerQty
            }), null);
        }
    }
}
