using Domain.Entities;

namespace Domain.Repositories
{
    public interface IGameTipRepository : IGenericRepository<GameTip>
    {
        Task<IEnumerable<GameTip>> GetActiveOrderedAsync();
        Task<(IEnumerable<GameTip> Tips, int TotalCount)> GetGameTipsAsync(
            bool? isActive,
            bool? isDeleted,
            string? search,
            int page,
            int pageSize);
    }
}
