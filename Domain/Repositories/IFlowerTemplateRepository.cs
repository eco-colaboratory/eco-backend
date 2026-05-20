using Domain.Entities;

namespace Domain.Repositories
{
    public interface IFlowerTemplateRepository : IGenericRepository<FlowerTemplate>
    {
        Task<(IEnumerable<FlowerTemplate> Templates, int TotalCount)> GetFlowerTemplatesAsync(Guid? synergyId, bool? isDeleted, string? sortBy, bool sortDescending, int page, int pageSize);
    }
}
