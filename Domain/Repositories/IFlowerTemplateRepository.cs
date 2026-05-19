using Domain.Entities;

namespace Domain.Repositories
{
    public interface IFlowerTemplateRepository : IGenericRepository<FlowerTemplate>
    {
        Task<(IEnumerable<FlowerTemplate> Templates, int TotalCount)> GetFlowerTemplatesAsync(Guid? synergyId, string? sortBy, bool sortDescending, int page, int pageSize);
    }
}
