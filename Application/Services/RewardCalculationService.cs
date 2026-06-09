using Application.DTOs.FocusSession;
using Application.Interfaces;
using Domain.Repositories;

namespace Application.Services
{
    public class RewardCalculationService : IRewardCalculationService
    {
        private static readonly Guid WateringCanId = Guid.Parse("d276067c-5426-48f7-b925-9a3c9ed309da");
        private static readonly Guid FertilizerId  = Guid.Parse("ec7e1e68-3dda-40db-a34a-72a783266f32");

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
