using Domain.Entities;

namespace Domain.Repositories
{
    public interface ICoinPackageRepository : IGenericRepository<CoinPackage>
    {
        Task<List<CoinPackage>> GetActiveAsync();
    }
}
