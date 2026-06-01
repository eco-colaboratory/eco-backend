using Application.DTOs.FocusSession;

namespace Application.Interfaces
{
    public interface IRewardCalculationService
    {
        List<RewardItemDto> Calculate(int durationMinutes);
    }
}
