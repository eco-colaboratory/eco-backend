using Application.DTOs.Item;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ItemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<ItemDto>? Success, ApiError? Error)> AddItemAsync(AddItemRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();

            var item = _mapper.Map<Item>(request);
            item.Id = Guid.NewGuid();

            await _unitOfWork.Items.AddAsync(item);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                var itemDto = _mapper.Map<ItemDto>(item);
                return (ApiResponse<ItemDto>.Create(itemDto, "Item added successfully"), null);
            }

            return (null, ApiError.Create(500, "Failed to add item"));
        }

        public async Task<(ApiResponse<IEnumerable<ItemDto>>? Success, ApiError? Error)> GetAllItemsAsync(ItemQueryParameters queryParams)
        {
            var (items, totalCount) = await _unitOfWork.Items.GetItemsAsync(
                queryParams.Type,
                queryParams.IsDeleted,
                queryParams.SortBy,
                queryParams.SortDescending,
                queryParams.Page,
                queryParams.PageSize
            );

            var itemDtos = _mapper.Map<IEnumerable<ItemDto>>(items);
            var metaData = new PaginationMeta(totalCount, queryParams.PageSize, queryParams.Page);

            return (ApiResponse<IEnumerable<ItemDto>>.Create(itemDtos, "Items retrieved successfully.", metaData), null);
        }

        public async Task<(ApiResponse<ItemDto>? Success, ApiError? Error)> GetItemByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid itemGuid))
            {
                return (null, ApiError.Create(400, "Invalid item ID."));
            }

            var item = await _unitOfWork.Items.GetByIdAsync(itemGuid);
            if (item == null)
            {
                return (null, ApiError.Create(404, "Item not found."));
            }

            var dto = _mapper.Map<ItemDto>(item);
            return (ApiResponse<ItemDto>.Create(dto, "Item retrieved successfully."), null);
        }
    }
}