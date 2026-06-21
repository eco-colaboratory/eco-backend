using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CoinPackageRepository : GenericRepository<CoinPackage>, ICoinPackageRepository
    {
        public CoinPackageRepository(AppDbContext context) : base(context) { }

        public async Task<List<CoinPackage>> GetActiveAsync()
            => await _dbSet.AsNoTracking().Where(p => p.IsActive).ToListAsync();
    }
}
