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

        public async Task<(IEnumerable<Item> Items, int TotalCount)> GetItemsAsync(ItemType? type, bool? isDeleted, string? sortBy, bool sortDescending, int page, int pageSize)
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

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "name":
                        query = sortDescending ? query.OrderByDescending(i => i.Name) : query.OrderBy(i => i.Name);
                        break;
                    case "price":
                        query = sortDescending ? query.OrderByDescending(i => i.Price) : query.OrderBy(i => i.Price);
                        break;
                    default:
                        query = query.OrderByDescending(i => i.CreatedAt);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(i => i.CreatedAt);
            }

            var totalCount = await query.CountAsync();

            var items = await query.Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

            return (items, totalCount);
        }
    }
}