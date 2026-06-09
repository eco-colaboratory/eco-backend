using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RewardTierConfigRepository : GenericRepository<RewardTierConfig>, IRewardTierConfigRepository
    {
        public RewardTierConfigRepository(AppDbContext context) : base(context) { }

        public async Task<List<RewardTierConfig>> GetAllSortedAsync()
            => await _dbSet.AsNoTracking().OrderBy(t => t.MinMinutes).ToListAsync();
    }
}
