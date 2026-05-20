using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class SynergyRepository : GenericRepository<Synergy>, ISynergyRepository
    {
        public SynergyRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Synergy?> GetSynergyWithTemplatesByIdAsync(System.Guid id)
        {
            return await _dbSet
                .Include(s => s.FlowerTemplates)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<(IEnumerable<Synergy> Synergies, int TotalCount)> GetSynergiesAsync(bool? isDeleted, string? sortBy, bool sortDescending, int page, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (isDeleted.HasValue)
            {
                query = query.Where(s => s.IsDeleted == isDeleted.Value);
            }

            if (!string.IsNullOrEmpty(sortBy))
            {
                if (sortBy.ToLower() == "name")
                {
                    query = sortDescending ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name);
                }
                else
                {
                    query = sortDescending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt);
                }
            }
            else
            {
                query = sortDescending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt);
            }

            // Include FlowerTemplates if needed
            query = query.Include(s => s.FlowerTemplates);

            var totalCount = await query.CountAsync();

            var synergies = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (synergies, totalCount);
        }
    }
}
