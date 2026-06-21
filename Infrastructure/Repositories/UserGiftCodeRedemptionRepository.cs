using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    /// <summary>
    /// Repository for UserGiftCodeRedemption. Phase 2 stub for TDD.
    /// Extends GenericRepository<UserGiftCodeRedemption> and implements IUserGiftCodeRedemptionRepository.
    /// </summary>
    public class UserGiftCodeRedemptionRepository : GenericRepository<UserGiftCodeRedemption>, IUserGiftCodeRedemptionRepository
    {
        public UserGiftCodeRedemptionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsAsync(Guid userId, Guid giftCodeId)
        {
            return await _dbSet.AnyAsync(r => r.UserId == userId && r.GiftCodeId == giftCodeId);
        }
    }
}
