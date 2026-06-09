using Domain.Entities;

namespace Domain.Repositories
{
    public interface IRewardTierConfigRepository : IGenericRepository<RewardTierConfig>
    {
        Task<List<RewardTierConfig>> GetAllSortedAsync();
    }
}
