using Application.DTOs.Inventory;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InventoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<InventoryDto>? Success, ApiError? Error)> GetInventoryAsync(string userId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var inventory = await _unitOfWork.Inventories.GetByUserIdWithDetailsAsync(userGuid);

            // Lazy-create for pre-existing users registered before this feature
            if (inventory == null)
            {
                await _unitOfWork.BeginTransactionAsync();
                inventory = new UserInventory { UserId = userGuid };
                await _unitOfWork.Inventories.AddAsync(inventory);
                await _unitOfWork.CommitAsync();
            }

            return (ApiResponse<InventoryDto>.Create(_mapper.Map<InventoryDto>(inventory), Constant.Success.InventoryRetrieved), null);
        }
    }
}
