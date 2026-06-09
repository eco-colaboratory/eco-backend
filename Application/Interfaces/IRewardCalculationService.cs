using Application.DTOs.FocusSession;

namespace Application.Interfaces
{
    public interface IRewardCalculationService
    {
        Task<List<RewardItemDto>> CalculateAsync(int durationMinutes);
    }
}
