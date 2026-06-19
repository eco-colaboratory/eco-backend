using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class GameTipRepository : GenericRepository<GameTip>, IGameTipRepository
    {
        public GameTipRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<GameTip>> GetActiveOrderedAsync()
        {
            return await _dbSet
                .Where(t => t.IsActive && !t.IsDeleted)
                .OrderBy(t => t.SortOrder)
                .ThenBy(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<(IEnumerable<GameTip> Tips, int TotalCount)> GetGameTipsAsync(
            bool? isActive,
            bool? isDeleted,
            string? search,
            int page,
            int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (isDeleted.HasValue)
            {
                query = query.Where(t => t.IsDeleted == isDeleted.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(t => t.IsActive == isActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(t =>
                    t.Title.ToLower().Contains(term) ||
                    t.Content.ToLower().Contains(term));
            }

            query = query.OrderBy(t => t.SortOrder).ThenBy(t => t.CreatedAt);

            var totalCount = await query.CountAsync();
            var tips = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (tips, totalCount);
        }
    }
}
