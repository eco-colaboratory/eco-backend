using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class DecorRepository : GenericRepository<Decor>, IDecorRepository
    {
        public DecorRepository(AppDbContext context) : base(context) { }

        public async Task<(IEnumerable<Decor> Decors, int TotalCount)> GetDecorsAsync(bool? isDeleted, string? sortBy, bool sortDescending, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (isDeleted.HasValue)
            {
                query = query.Where(d => d.IsDeleted == isDeleted.Value);
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "name":
                        query = sortDescending ? query.OrderByDescending(d => d.Name) : query.OrderBy(d => d.Name);
                        break;
                    case "price":
                        query = sortDescending ? query.OrderByDescending(d => d.Price) : query.OrderBy(d => d.Price);
                        break;
                    default:
                        query = query.OrderByDescending(d => d.CreatedAt);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(d => d.CreatedAt);
            }

            var totalCount = await query.CountAsync();

            var decors = await query.Skip((page - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToListAsync();

            return (decors, totalCount);
        }
    }
}
