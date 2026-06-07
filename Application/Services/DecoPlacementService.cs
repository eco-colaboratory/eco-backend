using Application.DTOs.DecoPlacement;
using Application.Helpers;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class DecoPlacementService : IDecoPlacementService
    {
        private static readonly HashSet<string> ValidScenes = new(StringComparer.OrdinalIgnoreCase) { "garden", "school" };

        private readonly IUnitOfWork _unitOfWork;

        public DecoPlacementService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(ApiResponse<DecoPlacementDto>? Success, ApiError? Error)> PlaceAsync(string userId, PlaceDecoRequest request)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(401, Constant.Error.InvalidUserId));

            if (!ValidScenes.Contains(request.SceneName))
                return (null, ApiError.Create(400, Constant.Error.InvalidSceneName));

            var inventoryItem = await _unitOfWork.Inventories.GetInventoryItemByIdForUserAsync(request.InventoryItemId, userGuid);
            if (inventoryItem == null)
                return (null, ApiError.Create(404, Constant.Error.InventoryNotFound));

            if (!inventoryItem.DecorId.HasValue)
                return (null, ApiError.Create(400, Constant.Error.NotADecorItem));

            await _unitOfWork.BeginTransactionAsync();

            var rows = await _unitOfWork.Inventories.DecrementQuantityIfPositiveAsync(request.InventoryItemId);
            if (rows == 0)
                return (null, ApiError.Create(400, Constant.Error.InsufficientDecorQuantity));

            var placement = new UserDecoPlacement
            {
                InventoryItemId = request.InventoryItemId,
                SceneName = request.SceneName.ToLower(),
                PositionX = MathF.Round(request.X, 1),
                PositionY = MathF.Round(request.Y, 1),
            };

            await _unitOfWork.DecoPlacemens.AddAsync(placement);
            await _unitOfWork.CommitAsync();

            var dto = ToDto(placement, inventoryItem);
            return (ApiResponse<DecoPlacementDto>.Create(dto, Constant.Success.DecoPlaced), null);
        }

        public async Task<(ApiResponse<List<DecoPlacementDto>>? Success, ApiError? Error)> GetBySceneAsync(string userId, string sceneName)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(401, Constant.Error.InvalidUserId));

            if (!ValidScenes.Contains(sceneName))
                return (null, ApiError.Create(400, Constant.Error.InvalidSceneName));

            var placements = await _unitOfWork.DecoPlacemens.GetByUserAndSceneAsync(userGuid, sceneName.ToLower());
            var dtos = placements.Select(p => ToDto(p, p.InventoryItem)).ToList();
            return (ApiResponse<List<DecoPlacementDto>>.Create(dtos, Constant.Success.DecosFetched), null);
        }

        public async Task<(ApiResponse<string>? Success, ApiError? Error)> BatchMoveAsync(string userId, BatchMoveDecoRequest request)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(401, Constant.Error.InvalidUserId));

            if (request.Moves.Count == 0)
                return (ApiResponse<string>.Create(Constant.Success.DecoBatchMoved, Constant.Success.DecoBatchMoved), null);

            var ids = request.Moves.Select(m => m.Id).ToList();
            var placements = await _unitOfWork.DecoPlacemens.GetByIdsForUserAsync(ids, userGuid);

            if (placements.Count != ids.Count)
                return (null, ApiError.Create(404, Constant.Error.DecoPlacementNotFound));

            var moveMap = request.Moves.ToDictionary(m => m.Id);
            foreach (var p in placements)
            {
                var entry = moveMap[p.Id];
                p.PositionX = MathF.Round(entry.X, 1);
                p.PositionY = MathF.Round(entry.Y, 1);
            }

            _unitOfWork.DecoPlacemens.UpdateRange(placements);
            await _unitOfWork.CommitAsync();

            return (ApiResponse<string>.Create(Constant.Success.DecoBatchMoved, Constant.Success.DecoBatchMoved), null);
        }

        public async Task<(ApiResponse<string>? Success, ApiError? Error)> RecallAsync(string userId, Guid placementId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(401, Constant.Error.InvalidUserId));

            var placement = await _unitOfWork.DecoPlacemens.GetByIdForUserAsync(placementId, userGuid);
            if (placement == null)
                return (null, ApiError.Create(404, Constant.Error.DecoPlacementNotFound));

            await _unitOfWork.BeginTransactionAsync();

            var inventoryItem = await _unitOfWork.Inventories.GetInventoryItemTrackedAsync(placement.InventoryItemId);
            if (inventoryItem != null)
            {
                inventoryItem.Quantity += 1;
                _unitOfWork.Inventories.UpdateInventoryItem(inventoryItem);
            }

            _unitOfWork.DecoPlacemens.Delete(placement);
            await _unitOfWork.CommitAsync();

            return (ApiResponse<string>.Create(Constant.Success.DecoRecalled, Constant.Success.DecoRecalled), null);
        }

        private static DecoPlacementDto ToDto(UserDecoPlacement p, InventoryItem ii)
        {
            var decor = ii.Decor;
            return new DecoPlacementDto
            {
                Id = p.Id,
                InventoryItemId = p.InventoryItemId,
                DecorId = ii.DecorId,
                DecorName = decor?.Name ?? string.Empty,
                DecorSlug = decor?.ImageUrl ?? string.Empty,
                DecorImageUrl = decor?.ImageUrl ?? string.Empty,
                SceneName = p.SceneName,
                X = p.PositionX,
                Y = p.PositionY,
            };
        }
    }
}
