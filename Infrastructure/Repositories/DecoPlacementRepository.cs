using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class DecoPlacementRepository : IDecoPlacementRepository
    {
        private readonly AppDbContext _context;

        public DecoPlacementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserDecoPlacement>> GetByUserAndSceneAsync(Guid userId, string sceneName)
        {
            return await _context.UserDecoPlacemens
                .Include(p => p.InventoryItem)
                    .ThenInclude(ii => ii.Decor)
                .Where(p => p.SceneName == sceneName
                    && p.InventoryItem.Inventory.UserId == userId
                    && !p.InventoryItem.IsDeleted)
                .ToListAsync();
        }

        public async Task<UserDecoPlacement?> GetByIdForUserAsync(Guid placementId, Guid userId)
        {
            return await _context.UserDecoPlacemens
                .Include(p => p.InventoryItem)
                    .ThenInclude(ii => ii.Inventory)
                .FirstOrDefaultAsync(p => p.Id == placementId
                    && p.InventoryItem.Inventory.UserId == userId
                    && !p.InventoryItem.IsDeleted);
        }

        public async Task<List<UserDecoPlacement>> GetByIdsForUserAsync(IEnumerable<Guid> ids, Guid userId)
        {
            return await _context.UserDecoPlacemens
                .Include(p => p.InventoryItem)
                    .ThenInclude(ii => ii.Inventory)
                .Where(p => ids.Contains(p.Id)
                    && p.InventoryItem.Inventory.UserId == userId
                    && !p.InventoryItem.IsDeleted)
                .ToListAsync();
        }

        public async Task AddAsync(UserDecoPlacement placement)
        {
            await _context.UserDecoPlacemens.AddAsync(placement);
        }

        public void UpdateRange(IEnumerable<UserDecoPlacement> placements)
        {
            _context.UserDecoPlacemens.UpdateRange(placements);
        }

        public void Delete(UserDecoPlacement placement)
        {
            _context.UserDecoPlacemens.Remove(placement);
        }
    }
}
