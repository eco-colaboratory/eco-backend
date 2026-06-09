using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserGardenRepository : GenericRepository<UserGarden>, IUserGardenRepository
    {
        public UserGardenRepository(AppDbContext context) : base(context) { }

        public async Task<UserGarden?> GetByUserIdWithDetailsAsync(Guid userId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(g => g.Plots.Where(p => !p.IsDeleted))
                    .ThenInclude(p => p.PlantedFlower)
                        .ThenInclude(pf => pf!.FlowerTemplate)
                .FirstOrDefaultAsync(g => g.UserId == userId && !g.IsDeleted);
        }

        // Tracked — callers mutate the returned plot and flower in the same transaction
        public async Task<Plot?> GetPlotByIdWithFlowerAsync(Guid plotId)
        {
            return await _context.Plots
                .Include(p => p.Garden)
                .Include(p => p.PlantedFlower)
                    .ThenInclude(pf => pf!.FlowerTemplate)
                .FirstOrDefaultAsync(p => p.Id == plotId && !p.IsDeleted);
        }

        public async Task AddRangePlotsAsync(IEnumerable<Plot> plots)
        {
            await _context.Plots.AddRangeAsync(plots);
        }

        public async Task AddPlantedFlowerAsync(PlantedFlower flower)
        {
            await _context.PlantedFlowers.AddAsync(flower);
        }

        public void UpdatePlot(Plot plot)
        {
            _context.Plots.Update(plot);
        }

        public void UpdatePlantedFlower(PlantedFlower flower)
        {
            _context.PlantedFlowers.Update(flower);
        }
    }
}
