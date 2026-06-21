using Domain.Entities;

namespace Domain.Repositories
{
    /// <summary>
    /// Repository interface for UserGiftCodeRedemption. Phase 2 stub for TDD.
    /// Extends IGenericRepository<UserGiftCodeRedemption> with custom query method.
    /// </summary>
    public interface IUserGiftCodeRedemptionRepository : IGenericRepository<UserGiftCodeRedemption>
    {
        /// <summary>
        /// Check if a user has already redeemed a specific gift code.
        /// Returns true if the (UserId, GiftCodeId) pair exists; false otherwise.
        /// </summary>
        Task<bool> ExistsAsync(Guid userId, Guid giftCodeId);
    }
}
