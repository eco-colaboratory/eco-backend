using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class InventoryRepository : GenericRepository<UserInventory>, IInventoryRepository
    {
        public InventoryRepository(AppDbContext context) : base(context) { }

        public async Task<UserInventory?> GetByUserIdWithDetailsAsync(Guid userId)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(ui => ui.InventoryItems.Where(ii => !ii.IsDeleted))
                    .ThenInclude(ii => ii.Item)
                .Include(ui => ui.InventoryItems.Where(ii => !ii.IsDeleted))
                    .ThenInclude(ii => ii.FlowerTemplate)
                .FirstOrDefaultAsync(ui => ui.UserId == userId && !ui.IsDeleted);
        }

        // Tracked — caller decrements quantity for care actions
        public async Task<InventoryItem?> GetInventoryItemForCareAsync(Guid inventoryId, ItemType itemType)
        {
            return await _context.InventoryItems
                .Include(ii => ii.Item)
                .FirstOrDefaultAsync(ii =>
                    ii.InventoryId == inventoryId &&
                    ii.Item != null &&
                    ii.Item.Type == itemType &&
                    ii.Quantity > 0 &&
                    !ii.IsDeleted);
        }

        // Tracked — caller decrements quantity for planting
        public async Task<InventoryItem?> GetSeedInventoryItemAsync(Guid inventoryId, Guid flowerTemplateId)
        {
            return await _context.InventoryItems
                .Include(ii => ii.FlowerTemplate)
                .FirstOrDefaultAsync(ii =>
                    ii.InventoryId == inventoryId &&
                    ii.FlowerTemplateId == flowerTemplateId &&
                    ii.Quantity > 0 &&
                    !ii.IsDeleted);
        }

        public async Task AddInventoryItemAsync(InventoryItem item)
        {
            await _context.InventoryItems.AddAsync(item);
        }

        public void UpdateInventoryItem(InventoryItem item)
        {
            _context.InventoryItems.Update(item);
        }

        public void DeleteInventoryItem(InventoryItem item)
        {
            _context.InventoryItems.Remove(item);
        }
    }
}
