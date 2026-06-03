using Application.DTOs.FocusSession;
using Application.Interfaces;

namespace Application.Services
{
    // Reward tier table (Pomodoro milestones).
    // TargetDuration is used intentionally — in Pomodoro the timer fires at zero,
    // so the user focused for exactly the duration they set.
    // Pesticide tier (≥100 min) is omitted — item not yet seeded in DB.
    public class RewardCalculationService : IRewardCalculationService
    {
        private static readonly Guid WateringCanId = Guid.Parse("3c9606a3-f3ed-4491-9793-45f1dcd81511");
        private static readonly Guid FertilizerId  = Guid.Parse("37ea3e52-1cbc-45b1-856f-dabd569b61f7");

        public List<RewardItemDto> Calculate(int durationMinutes)
        {
            if (durationMinutes < 25)
                return [];

            if (durationMinutes < 50)
                return
                [
                    new RewardItemDto { ItemId = WateringCanId, ItemName = "Watering Can", Quantity = 2 }
                ];

            if (durationMinutes < 75)
                return
                [
                    new RewardItemDto { ItemId = WateringCanId, ItemName = "Watering Can", Quantity = 2 },
                    new RewardItemDto { ItemId = FertilizerId,  ItemName = "Fertilizer",   Quantity = 1 }
                ];

            // ≥75 min (covers 75–99 and ≥100 since Pesticide is unavailable)
            return
            [
                new RewardItemDto { ItemId = WateringCanId, ItemName = "Watering Can", Quantity = 3 },
                new RewardItemDto { ItemId = FertilizerId,  ItemName = "Fertilizer",   Quantity = 2 }
            ];
        }
    }
}
