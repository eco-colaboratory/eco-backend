using Application.DTOs.FocusSession;
using Application.Interfaces;
using Domain.Repositories;

namespace Application.Services
{
    public class RewardCalculationService : IRewardCalculationService
    {
        private static readonly Guid WateringCanId = Guid.Parse("3c9606a3-f3ed-4491-9793-45f1dcd81511");
        private static readonly Guid FertilizerId  = Guid.Parse("37ea3e52-1cbc-45b1-856f-dabd569b61f7");

        private readonly IRewardTierConfigRepository _repo;

        public RewardCalculationService(IRewardTierConfigRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<RewardItemDto>> CalculateAsync(int durationMinutes)
        {
            var tiers = await _repo.GetAllSortedAsync();
            var tier = tiers.LastOrDefault(t => durationMinutes >= t.MinMinutes);
            if (tier == null)
                return [];

            var result = new List<RewardItemDto>();
            if (tier.WateringCanQty > 0)
                result.Add(new RewardItemDto { ItemId = WateringCanId, ItemName = "Watering Can", Quantity = tier.WateringCanQty });
            if (tier.FertilizerQty > 0)
                result.Add(new RewardItemDto { ItemId = FertilizerId, ItemName = "Fertilizer", Quantity = tier.FertilizerQty });
            return result;
        }
    }
}
