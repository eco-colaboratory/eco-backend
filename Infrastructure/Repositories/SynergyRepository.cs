using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class SynergyRepository : GenericRepository<Synergy>, ISynergyRepository
    {
        public SynergyRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Synergy?> GetSynergyWithTemplatesByIdAsync(Guid id)
        {
            return await _dbSet
                .Include(s => s.FlowerTemplates)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<(IEnumerable<Synergy> Synergies, int TotalCount)> GetSynergiesAsync(bool? isDeleted, string? search, string? sortBy, bool sortDescending, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (isDeleted.HasValue)
            {
                query = query.Where(s => s.IsDeleted == isDeleted.Value);
            }

            query = SearchQueryHelper.ApplyNameSearch(query, search);
            query = ApplySort(query, sortBy, sortDescending);
            query = query.Include(s => s.FlowerTemplates);

            var totalCount = await query.CountAsync();

            var synergies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (synergies, totalCount);
        }

        private static IQueryable<Synergy> ApplySort(IQueryable<Synergy> query, string? sortBy, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                return QuerySortHelper.DefaultCreatedAtDescending(query);
            }

            return sortBy.ToLower() switch
            {
                "name" => sortDescending ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name),
                "createdat" => sortDescending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt),
                _ => QuerySortHelper.DefaultCreatedAtDescending(query),
            };
        }
    }
}
