using Domain.Entities;

namespace Domain.Repositories
{
    /// <summary>
    /// Repository interface for GiftCode. Phase 2 stub for TDD.
    /// Extends IGenericRepository<GiftCode> with custom query method.
    /// </summary>
    public interface IGiftCodeRepository : IGenericRepository<GiftCode>
    {
        /// <summary>
        /// Get a gift code by its code string, including all Rewards.
        /// Returns null if not found.
        /// </summary>
        Task<GiftCode?> GetByCodeAsync(string code);

        /// <summary>
        /// Get a gift code by id, including all Rewards. Used for admin edit (Rewards replace).
        /// Returns null if not found.
        /// </summary>
        Task<GiftCode?> GetByIdWithRewardsAsync(Guid id);

        /// <summary>
        /// Get paginated list of all gift codes including Rewards.
        /// Returns (items, totalCount) following the codebase pagination pattern.
        /// </summary>
        Task<(IEnumerable<GiftCode> Items, int TotalCount)> GetAllPagedAsync(int page, int pageSize);
    }
}
