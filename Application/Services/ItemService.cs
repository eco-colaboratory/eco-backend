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
                return (ApiResponse<ItemDto>.Create(itemDto, Constant.Success.ItemAdded), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToAddItem));
        }

        public async Task<(ApiResponse<IEnumerable<ItemDto>>? Success, ApiError? Error)> GetAllItemsAsync(ItemQueryParameters queryParams)
        {
            var (items, totalCount) = await _unitOfWork.Items.GetItemsAsync(
                queryParams.Type,
                queryParams.IsDeleted,
                queryParams.Search,
                queryParams.SortBy,
                queryParams.SortDescending,
                queryParams.Page,
                queryParams.PageSize
            );

            var itemDtos = _mapper.Map<IEnumerable<ItemDto>>(items);
            var metaData = new PaginationMeta(totalCount, queryParams.PageSize, queryParams.Page);

            return (ApiResponse<IEnumerable<ItemDto>>.Create(itemDtos, Constant.Success.ItemsRetrieved, metaData), null);
        }

        public async Task<(ApiResponse<ItemDto>? Success, ApiError? Error)> GetItemByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid itemGuid))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidItemId));
            }

            var item = await _unitOfWork.Items.GetByIdAsync(itemGuid);
            if (item == null)
            {
                return (null, ApiError.Create(404, Constant.Error.ItemNotFound));
            }

            var dto = _mapper.Map<ItemDto>(item);
            return (ApiResponse<ItemDto>.Create(dto, Constant.Success.ItemRetrieved), null);
        }

        public async Task<(ApiResponse<ItemDto>? Success, ApiError? Error)> UpdateItemAsync(string id, UpdateItemRequest request)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid itemGuid))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidItemId));
            }

            var item = await _unitOfWork.Items.GetByIdAsync(itemGuid);
            if (item == null)
            {
                return (null, ApiError.Create(404, Constant.Error.ItemNotFound));
            }

            if (item.IsDeleted)
            {
                return (null, ApiError.Create(400, Constant.Error.CannotUpdateDeletedItem));
            }

            bool isUpdated = false;

            if (!string.IsNullOrEmpty(request.Name) && request.Name != item.Name)
            {
                item.Name = request.Name;
                isUpdated = true;
            }

            if (request.Price.HasValue && request.Price.Value != item.Price)
            {
                item.Price = request.Price.Value;
                isUpdated = true;
            }

            if (!string.IsNullOrEmpty(request.ImageUrl) && request.ImageUrl != item.ImageUrl)
            {
                item.ImageUrl = request.ImageUrl;
                isUpdated = true;
            }

            if (request.CooldownTime.HasValue && request.CooldownTime.Value != item.CooldownTime)
            {
                item.CooldownTime = request.CooldownTime.Value;
                isUpdated = true;
            }

            if (request.Type.HasValue && request.Type.Value != item.Type)
            {
                item.Type = request.Type.Value;
                isUpdated = true;
            }

            if (request.ReceivedExp.HasValue && request.ReceivedExp.Value != item.ReceivedExp)
            {
                item.ReceivedExp = request.ReceivedExp.Value;
                isUpdated = true;
            }

            if (isUpdated)
            {
                await _unitOfWork.BeginTransactionAsync();
                _unitOfWork.Items.Update(item);
                var result = await _unitOfWork.CommitAsync();
                if (result <= 0)
                {
                    return (null, ApiError.Create(500, Constant.Error.FailedToUpdateItem));
                }
            }

            var dto = _mapper.Map<ItemDto>(item);
            return (ApiResponse<ItemDto>.Create(dto, Constant.Success.ItemUpdated), null);
        }

        public async Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteItemAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid itemGuid))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidItemId));
            }

            var item = await _unitOfWork.Items.GetByIdAsync(itemGuid);
            if (item == null)
            {
                return (null, ApiError.Create(404, Constant.Error.ItemNotFound));
            }

            if (item.IsDeleted)
            {
                return (null, ApiError.Create(400, Constant.Error.ItemAlreadyDeleted));
            }
            await _unitOfWork.BeginTransactionAsync();
            item.IsDeleted = true;
            _unitOfWork.Items.Update(item);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                return (ApiResponse<bool>.Create(true, Constant.Success.ItemDeleted), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToDeleteItem));
        }
    }
}