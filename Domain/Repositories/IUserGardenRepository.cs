using Domain.Entities;

namespace Domain.Repositories
{
    /// <summary>
    /// DB constraints enforced in migration:
    /// - UserGarden.UserId has a unique index (prevents duplicate gardens per user)
    /// </summary>
    public interface IUserGardenRepository : IGenericRepository<UserGarden>
    {
        Task<UserGarden?> GetByUserIdWithDetailsAsync(Guid userId);
        Task<Plot?> GetPlotByIdWithFlowerAsync(Guid plotId);
        Task AddRangePlotsAsync(IEnumerable<Plot> plots);
        Task AddPlantedFlowerAsync(PlantedFlower flower);
        void UpdatePlot(Plot plot);
        void UpdatePlantedFlower(PlantedFlower flower);
    }
}
