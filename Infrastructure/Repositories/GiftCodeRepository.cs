using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    /// <summary>
    /// Repository for GiftCode. Phase 2 stub for TDD.
    /// Extends GenericRepository<GiftCode> and implements IGiftCodeRepository.
    /// </summary>
    public class GiftCodeRepository : GenericRepository<GiftCode>, IGiftCodeRepository
    {
        public GiftCodeRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<GiftCode?> GetByCodeAsync(string code)
        {
            return await _dbSet.Include(g => g.Rewards).FirstOrDefaultAsync(g => g.Code == code);
        }

        public async Task<GiftCode?> GetByIdWithRewardsAsync(Guid id)
        {
            return await _dbSet.Include(g => g.Rewards).FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<(IEnumerable<GiftCode> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize)
        {
            var countTask = _dbSet.CountAsync();
            var itemsTask = _dbSet.Include(g => g.Rewards)
                .OrderByDescending(g => g.IsActive)
                .ThenBy(g => g.ExpiryDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            await Task.WhenAll(countTask, itemsTask);
            return (itemsTask.Result, countTask.Result);
        }
    }
}
