using Application.DTOs.Item;
using Application.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IItemService
    {
        Task<(ApiResponse<ItemDto>? Success, ApiError? Error)> AddItemAsync(AddItemRequest request);
        Task<(ApiResponse<IEnumerable<ItemDto>>? Success, ApiError? Error)> GetAllItemsAsync(ItemQueryParameters queryParams);
        Task<(ApiResponse<ItemDto>? Success, ApiError? Error)> GetItemByIdAsync(string id);
        Task<(ApiResponse<ItemDto>? Success, ApiError? Error)> UpdateItemAsync(string id, UpdateItemRequest request);
        Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteItemAsync(string id);
    }
}