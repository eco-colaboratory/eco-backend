using Domain.Entities;

namespace Domain.Repositories
{
    public interface IDecoPlacementRepository
    {
        Task<List<UserDecoPlacement>> GetByUserAndSceneAsync(Guid userId, string sceneName);
        Task<UserDecoPlacement?> GetByIdForUserAsync(Guid placementId, Guid userId);
        Task<List<UserDecoPlacement>> GetByIdsForUserAsync(IEnumerable<Guid> ids, Guid userId);
        Task AddAsync(UserDecoPlacement placement);
        void UpdateRange(IEnumerable<UserDecoPlacement> placements);
        void Delete(UserDecoPlacement placement);
    }
}
