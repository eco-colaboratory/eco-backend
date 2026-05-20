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

        public async Task<(IEnumerable<FlowerTemplate> Templates, int TotalCount)> GetFlowerTemplatesAsync(Guid? synergyId, bool? isDeleted, string? sortBy, bool sortDescending, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (isDeleted.HasValue)
            {
                query = query.Where(t => t.IsDeleted == isDeleted.Value);
            }

            if (synergyId.HasValue)
            {
                query = query.Where(t => t.SynergyId == synergyId.Value);
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "name":
                        query = sortDescending ? query.OrderByDescending(t => t.Name) : query.OrderBy(t => t.Name);
                        break;
                    case "baseprice":
                        query = sortDescending ? query.OrderByDescending(t => t.BasePrice) : query.OrderBy(t => t.BasePrice);
                        break;
                    default:
                        query = query.OrderByDescending(t => t.CreatedAt);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt);
            }

            var totalCount = await query.CountAsync();

            var templates = await query.Skip((page - 1) * pageSize)
                                       .Take(pageSize)
                                       .ToListAsync();

            return (templates, totalCount);
        }
    }
}
