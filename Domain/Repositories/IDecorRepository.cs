using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IDecorRepository : IGenericRepository<Decor>
    {
        Task<(IEnumerable<Decor> Decors, int TotalCount)> GetDecorsAsync(bool? isDeleted, string? search, string? sortBy, bool sortDescending, int page, int pageSize);
    }
}
