using Application.DTOs.FocusSession;
using Application.Helpers;
using Application.Interfaces;
using Domain.Entities;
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

        public async Task<ApiResponse<RewardTierConfigDto>> CreateAsync(CreateRewardTierRequest request)
        {
            var tier = new RewardTierConfig
            {
                MinMinutes = request.MinMinutes,
                WateringCanQty = request.WateringCanQty,
                FertilizerQty = request.FertilizerQty
            };
            await _unitOfWork.RewardTierConfigs.AddAsync(tier);
            await _unitOfWork.CommitAsync();
            return ApiResponse<RewardTierConfigDto>.Create(ToDto(tier));
        }

        public async Task<List<RewardTierConfigDto>> GetAllAsync()
        {
            var tiers = await _unitOfWork.RewardTierConfigs.GetAllSortedAsync();
            return tiers.Select(ToDto).ToList();
        }

        public async Task<(ApiResponse<RewardTierConfigDto>? Success, ApiError? Error)> UpdateAsync(Guid id, UpdateRewardTierRequest request)
        {
            var tier = await _unitOfWork.RewardTierConfigs.GetByIdAsync(id);
            if (tier == null)
                return (null, ApiError.Create(404, "Reward tier not found."));

            tier.MinMinutes = request.MinMinutes ?? tier.MinMinutes;
            tier.WateringCanQty = request.WateringCanQty ?? tier.WateringCanQty;
            tier.FertilizerQty = request.FertilizerQty ?? tier.FertilizerQty;
            _unitOfWork.RewardTierConfigs.Update(tier);
            await _unitOfWork.CommitAsync();

            return (ApiResponse<RewardTierConfigDto>.Create(ToDto(tier)), null);
        }

        public async Task<ApiError?> DeleteAsync(Guid id)
        {
            var stub = new RewardTierConfig { Id = id };
            _unitOfWork.RewardTierConfigs.Delete(stub);
            var rows = await _unitOfWork.CommitAsync();
            return rows == 0 ? ApiError.Create(404, "Reward tier not found.") : null;
        }

        private static RewardTierConfigDto ToDto(RewardTierConfig t) => new()
        {
            Id = t.Id,
            MinMinutes = t.MinMinutes,
            WateringCanQty = t.WateringCanQty,
            FertilizerQty = t.FertilizerQty
        };
    }
}
