using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class FlowerTemplateRepository : GenericRepository<FlowerTemplate>, IFlowerTemplateRepository
    {
        public FlowerTemplateRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<(IEnumerable<FlowerTemplate> Templates, int TotalCount)> GetFlowerTemplatesAsync(bool? isDeleted, string? search, string? sortBy, bool sortDescending, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (isDeleted.HasValue)
            {
                query = query.Where(t => t.IsDeleted == isDeleted.Value);
            }

            query = SearchQueryHelper.ApplyNameSearch(query, search);
            query = ApplySort(query, sortBy, sortDescending);

            var totalCount = await query.CountAsync();

            var templates = await query.Skip((page - 1) * pageSize)
                                       .Take(pageSize)
                                       .ToListAsync();

            return (templates, totalCount);
        }

        private static IQueryable<FlowerTemplate> ApplySort(IQueryable<FlowerTemplate> query, string? sortBy, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                return QuerySortHelper.DefaultCreatedAtDescending(query);
            }

            return sortBy.ToLower() switch
            {
                "name" => sortDescending ? query.OrderByDescending(t => t.Name) : query.OrderBy(t => t.Name),
                "baseprice" => sortDescending ? query.OrderByDescending(t => t.BasePrice) : query.OrderBy(t => t.BasePrice),
                "createdat" => sortDescending ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt),
                _ => QuerySortHelper.DefaultCreatedAtDescending(query),
            };
        }
    }
}
