using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class DecorRepository : GenericRepository<Decor>, IDecorRepository
    {
        public DecorRepository(AppDbContext context) : base(context) { }

        public async Task<(IEnumerable<Decor> Decors, int TotalCount)> GetDecorsAsync(bool? isDeleted, string? search, string? sortBy, bool sortDescending, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (isDeleted.HasValue)
            {
                query = query.Where(d => d.IsDeleted == isDeleted.Value);
            }

            query = SearchQueryHelper.ApplyNameSearch(query, search);
            query = ApplySort(query, sortBy, sortDescending);

            var totalCount = await query.CountAsync();

            var decors = await query.Skip((page - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToListAsync();

            return (decors, totalCount);
        }

        private static IQueryable<Decor> ApplySort(IQueryable<Decor> query, string? sortBy, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                return QuerySortHelper.DefaultCreatedAtDescending(query);
            }

            return sortBy.ToLower() switch
            {
                "name" => sortDescending ? query.OrderByDescending(d => d.Name) : query.OrderBy(d => d.Name),
                "price" => sortDescending ? query.OrderByDescending(d => d.Price) : query.OrderBy(d => d.Price),
                "createdat" => sortDescending ? query.OrderByDescending(d => d.CreatedAt) : query.OrderBy(d => d.CreatedAt),
                _ => QuerySortHelper.DefaultCreatedAtDescending(query),
            };
        }
    }
}
