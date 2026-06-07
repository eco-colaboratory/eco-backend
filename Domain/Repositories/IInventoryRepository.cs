using Domain.Entities;
using Domain.Enums;

namespace Domain.Repositories
{
    /// <summary>
    /// DB constraints enforced in migration:
    /// - (InventoryId, ItemId) composite unique index where ItemId IS NOT NULL
    /// </summary>
    public interface IInventoryRepository : IGenericRepository<UserInventory>
    {
        Task<UserInventory?> GetByUserIdWithDetailsAsync(Guid userId);
        Task<UserInventory?> GetByUserIdTrackedAsync(Guid userId);
        Task<InventoryItem?> GetInventoryItemByItemIdAsync(Guid inventoryId, Guid itemId);
        Task<InventoryItem?> GetInventoryItemByFlowerTemplateIdAsync(Guid inventoryId, Guid flowerTemplateId);
        Task<InventoryItem?> GetInventoryItemByDecorIdAsync(Guid inventoryId, Guid decorId);
        Task<InventoryItem?> GetSeedInventoryItemAsync(Guid inventoryId, Guid flowerTemplateId);
        Task<InventoryItem?> GetInventoryItemForCareAsync(Guid inventoryId, ItemType itemType);
        Task AddInventoryItemAsync(InventoryItem item);
        void UpdateInventoryItem(InventoryItem item);
        void DeleteInventoryItem(InventoryItem item);
        Task<int> DecrementQuantityIfPositiveAsync(Guid inventoryItemId);
        Task<InventoryItem?> GetInventoryItemByIdForUserAsync(Guid inventoryItemId, Guid userId);
        Task<InventoryItem?> GetInventoryItemTrackedAsync(Guid inventoryItemId);
    }
}
