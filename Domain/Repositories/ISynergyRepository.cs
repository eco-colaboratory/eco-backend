using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface ISynergyRepository : IGenericRepository<Synergy>
    {
        Task<(IEnumerable<Synergy> Synergies, int TotalCount)> GetSynergiesAsync(bool? isDeleted, string? search, string? sortBy, bool sortDescending, int page, int pageSize);
        Task<Synergy?> GetSynergyWithTemplatesByIdAsync(System.Guid id);
    }
}
