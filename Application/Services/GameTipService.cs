using Application.DTOs.GameTip;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class GameTipService : IGameTipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GameTipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<IEnumerable<GameTipDto>>? Success, ApiError? Error)> GetAllAsync(GameTipQueryParameters queryParams)
        {
            var isActive = queryParams.IsActive ?? true;
            var isDeleted = queryParams.IsDeleted ?? false;

            var (tips, totalCount) = await _unitOfWork.GameTips.GetGameTipsAsync(
                isActive,
                isDeleted,
                queryParams.Search,
                queryParams.Page,
                queryParams.PageSize);

            var dtos = _mapper.Map<IEnumerable<GameTipDto>>(tips);
            var metaData = new PaginationMeta(totalCount, queryParams.PageSize, queryParams.Page);

            return (ApiResponse<IEnumerable<GameTipDto>>.Create(dtos, "Game tips retrieved successfully", metaData), null);
        }

        public async Task<(ApiResponse<GameTipDto>? Success, ApiError? Error)> GetByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid tipGuid))
            {
                return (null, ApiError.Create(400, "Invalid game tip id."));
            }

            var tip = await _unitOfWork.GameTips.GetByIdAsync(tipGuid);
            if (tip == null || tip.IsDeleted)
            {
                return (null, ApiError.Create(404, "Game tip not found."));
            }

            return (ApiResponse<GameTipDto>.Create(_mapper.Map<GameTipDto>(tip), "Game tip retrieved successfully"), null);
        }

        public async Task<(ApiResponse<GameTipDto>? Success, ApiError? Error)> AddAsync(AddGameTipRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();

            var tip = _mapper.Map<GameTip>(request);
            tip.Id = Guid.NewGuid();

            await _unitOfWork.GameTips.AddAsync(tip);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                return (ApiResponse<GameTipDto>.Create(_mapper.Map<GameTipDto>(tip), "Game tip added successfully"), null);
            }

            return (null, ApiError.Create(500, "Failed to add game tip."));
        }

        public async Task<(ApiResponse<GameTipDto>? Success, ApiError? Error)> UpdateAsync(string id, UpdateGameTipRequest request)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid tipGuid))
            {
                return (null, ApiError.Create(400, "Invalid game tip id."));
            }

            var tip = await _unitOfWork.GameTips.GetByIdAsync(tipGuid);
            if (tip == null || tip.IsDeleted)
            {
                return (null, ApiError.Create(404, "Game tip not found."));
            }

            var isUpdated = false;

            if (!string.IsNullOrEmpty(request.Title) && request.Title != tip.Title)
            {
                tip.Title = request.Title;
                isUpdated = true;
            }

            if (!string.IsNullOrEmpty(request.Content) && request.Content != tip.Content)
            {
                tip.Content = request.Content;
                isUpdated = true;
            }

            if (request.SortOrder.HasValue && request.SortOrder.Value != tip.SortOrder)
            {
                tip.SortOrder = request.SortOrder.Value;
                isUpdated = true;
            }

            if (request.IsActive.HasValue && request.IsActive.Value != tip.IsActive)
            {
                tip.IsActive = request.IsActive.Value;
                isUpdated = true;
            }

            if (isUpdated)
            {
                tip.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.BeginTransactionAsync();
                _unitOfWork.GameTips.Update(tip);
                var result = await _unitOfWork.CommitAsync();
                if (result <= 0)
                {
                    return (null, ApiError.Create(500, "Failed to update game tip."));
                }
            }

            return (ApiResponse<GameTipDto>.Create(_mapper.Map<GameTipDto>(tip), "Game tip updated successfully"), null);
        }

        public async Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid tipGuid))
            {
                return (null, ApiError.Create(400, "Invalid game tip id."));
            }

            var tip = await _unitOfWork.GameTips.GetByIdAsync(tipGuid);
            if (tip == null)
            {
                return (null, ApiError.Create(404, "Game tip not found."));
            }

            if (tip.IsDeleted)
            {
                return (null, ApiError.Create(400, "Game tip already deleted."));
            }

            await _unitOfWork.BeginTransactionAsync();
            tip.IsDeleted = true;
            tip.DeletedAt = DateTime.UtcNow;
            _unitOfWork.GameTips.Update(tip);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                return (ApiResponse<bool>.Create(true, "Game tip deleted successfully"), null);
            }

            return (null, ApiError.Create(500, "Failed to delete game tip."));
        }
    }
}
