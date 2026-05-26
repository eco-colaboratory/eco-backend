using Domain.Entities;
using Domain.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IItemRepository : IGenericRepository<Item>
    {
        Task<(IEnumerable<Item> Items, int TotalCount)> GetItemsAsync(ItemType? type, bool? isDeleted, string? search, string? sortBy, bool sortDescending, int page, int pageSize);
    }
}
