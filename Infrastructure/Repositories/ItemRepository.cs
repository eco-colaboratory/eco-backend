using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ItemRepository : GenericRepository<Item>, IItemRepository
    {
        public ItemRepository(AppDbContext context) : base(context) { }

        public async Task<(IEnumerable<Item> Items, int TotalCount)> GetItemsAsync(ItemType? type, bool? isDeleted, string? search, string? sortBy, bool sortDescending, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (isDeleted.HasValue)
            {
                query = query.Where(i => i.IsDeleted == isDeleted.Value);
            }

            if (type.HasValue)
            {
                query = query.Where(i => i.Type == type.Value);
            }

            query = SearchQueryHelper.ApplyNameSearch(query, search);
            query = ApplySort(query, sortBy, sortDescending);

            var totalCount = await query.CountAsync();

            var items = await query.Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

            return (items, totalCount);
        }

        private static IQueryable<Item> ApplySort(IQueryable<Item> query, string? sortBy, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                return QuerySortHelper.DefaultCreatedAtDescending(query);
            }

            return sortBy.ToLower() switch
            {
                "name" => sortDescending ? query.OrderByDescending(i => i.Name) : query.OrderBy(i => i.Name),
                "price" => sortDescending ? query.OrderByDescending(i => i.Price) : query.OrderBy(i => i.Price),
                "createdat" => sortDescending ? query.OrderByDescending(i => i.CreatedAt) : query.OrderBy(i => i.CreatedAt),
                _ => QuerySortHelper.DefaultCreatedAtDescending(query),
            };
        }
    }
}
