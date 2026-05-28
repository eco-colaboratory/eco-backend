using Application.DTOs.Garden;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;

namespace Application.Services
{
    public class GardenService : IGardenService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GardenService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<GardenStateDto>? Success, ApiError? Error)> GetOrCreateGardenAsync(string userId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var garden = await _unitOfWork.UserGardens.GetByUserIdWithDetailsAsync(userGuid);
            if (garden == null)
            {
                try
                {
                    await _unitOfWork.BeginTransactionAsync();
                    var newGarden = new UserGarden
                    {
                        UserId = userGuid,
                        GardenName = "My Garden",
                        Plots = Enumerable.Range(0, 12)
                            .Select(i => new Plot { PlotIndex = i })
                            .ToList()
                    };
                    await _unitOfWork.UserGardens.AddAsync(newGarden);
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception)
                {
                    // Concurrent first call hit unique constraint â€” re-query the already-created garden
                }

                garden = await _unitOfWork.UserGardens.GetByUserIdWithDetailsAsync(userGuid);
                if (garden == null)
                    return (null, ApiError.Create(500, Constant.Error.GardenNotFound));
            }

            return (ApiResponse<GardenStateDto>.Create(_mapper.Map<GardenStateDto>(garden), Constant.Success.GardenRetrieved), null);
        }

        public async Task<(ApiResponse<PlotDto>? Success, ApiError? Error)> PlantFlowerAsync(string userId, string plotId, PlantRequest request)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));
            if (!Guid.TryParse(plotId, out var plotGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidPlotId));
            if (!Guid.TryParse(request.FlowerTemplateId, out var templateGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidFlowerTemplateId));

            var plot = await _unitOfWork.UserGardens.GetPlotByIdWithFlowerAsync(plotGuid);
            if (plot?.Garden == null)
                return (null, ApiError.Create(404, Constant.Error.PlotNotFound));
            if (plot.Garden.UserId != userGuid)
                return (null, ApiError.Create(403, Constant.Exception.Unauthorized));
            if (plot.PlantedFlowerId != null)
                return (null, ApiError.Create(400, Constant.Error.PlotOccupied));

            var inventory = await _unitOfWork.Inventories.GetByUserIdWithDetailsAsync(userGuid);
            if (inventory == null)
                return (null, ApiError.Create(404, Constant.Error.InventoryNotFound));

            var seedItem = await _unitOfWork.Inventories.GetSeedInventoryItemAsync(inventory.Id, templateGuid);
            if (seedItem == null || seedItem.Quantity <= 0)
                return (null, ApiError.Create(400, Constant.Error.FlowerTemplateNotInInventory));

            await _unitOfWork.BeginTransactionAsync();

            seedItem.Quantity--;
            if (seedItem.Quantity <= 0)
                _unitOfWork.Inventories.DeleteInventoryItem(seedItem);

            var flower = new PlantedFlower
            {
                FlowerTemplateId = templateGuid,
                UserId = userGuid,
                PlotId = plotGuid,
                CurrentXp = 0,
                PlantedAt = DateTime.UtcNow
            };
            await _unitOfWork.UserGardens.AddPlantedFlowerAsync(flower);
            plot.PlantedFlowerId = flower.Id;
            _unitOfWork.UserGardens.UpdatePlot(plot);

            await _unitOfWork.CommitAsync();

            var updatedPlot = await _unitOfWork.UserGardens.GetPlotByIdWithFlowerAsync(plotGuid);
            if (updatedPlot == null) return (null, ApiError.Create(500, Constant.Error.PlotNotFound));
            return (ApiResponse<PlotDto>.Create(_mapper.Map<PlotDto>(updatedPlot), Constant.Success.FlowerPlanted), null);
        }

        public async Task<(ApiResponse<CareResponseDto>? Success, ApiError? Error)> CareForFlowerAsync(string userId, string plotId, CareRequest request)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));
            if (!Guid.TryParse(plotId, out var plotGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidPlotId));

            var plot = await _unitOfWork.UserGardens.GetPlotByIdWithFlowerAsync(plotGuid);
            if (plot?.Garden == null)
                return (null, ApiError.Create(404, Constant.Error.PlotNotFound));
            if (plot.Garden.UserId != userGuid)
                return (null, ApiError.Create(403, Constant.Exception.Unauthorized));
            if (plot.PlantedFlower == null)
                return (null, ApiError.Create(400, Constant.Error.PlotEmpty));

            var itemType = (ItemType)request.Action;

            var inventory = await _unitOfWork.Inventories.GetByUserIdWithDetailsAsync(userGuid);
            if (inventory == null)
                return (null, ApiError.Create(404, Constant.Error.InventoryNotFound));

            var careItem = await _unitOfWork.Inventories.GetInventoryItemForCareAsync(inventory.Id, itemType);
            if (careItem?.Item == null)
                return (null, ApiError.Create(400, Constant.Error.InsufficientItem));

            var flower = plot.PlantedFlower;
            var lastCareAt = request.Action switch
            {
                CareAction.Water => flower.LastWateredAt,
                CareAction.Fertilize => flower.LastFertilizedAt,
                CareAction.Pesticide => flower.LastPesticideAt,
                _ => null
            };

            if (lastCareAt.HasValue)
            {
                var elapsedSeconds = (DateTime.UtcNow - lastCareAt.Value).TotalSeconds;
                if (elapsedSeconds < careItem.Item.CooldownTime)
                    return (null, ApiError.Create(400, Constant.Error.CareOnCooldown));
            }

            await _unitOfWork.BeginTransactionAsync();

            careItem.Quantity--;
            if (careItem.Quantity <= 0)
                _unitOfWork.Inventories.DeleteInventoryItem(careItem);

            flower.CurrentXp += careItem.Item.ReceivedExp;
            var now = DateTime.UtcNow;
            switch (request.Action)
            {
                case CareAction.Water: flower.LastWateredAt = now; break;
                case CareAction.Fertilize: flower.LastFertilizedAt = now; break;
                case CareAction.Pesticide: flower.LastPesticideAt = now; break;
            }
            _unitOfWork.UserGardens.UpdatePlantedFlower(flower);

            await _unitOfWork.CommitAsync();

            var updatedPlot = await _unitOfWork.UserGardens.GetPlotByIdWithFlowerAsync(plotGuid);
            if (updatedPlot == null) return (null, ApiError.Create(500, Constant.Error.PlotNotFound));
            var response = new CareResponseDto
            {
                UpdatedPlot = _mapper.Map<PlotDto>(updatedPlot),
                ConsumedItemId = careItem.ItemId ?? Guid.Empty,
                RemainingQuantity = careItem.Quantity
            };
            return (ApiResponse<CareResponseDto>.Create(response, Constant.Success.CareDone), null);
        }

        public async Task<(ApiResponse<HarvestRewardDto>? Success, ApiError? Error)> HarvestFlowerAsync(string userId, string plotId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));
            if (!Guid.TryParse(plotId, out var plotGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidPlotId));

            var plot = await _unitOfWork.UserGardens.GetPlotByIdWithFlowerAsync(plotGuid);
            if (plot?.Garden == null)
                return (null, ApiError.Create(404, Constant.Error.PlotNotFound));
            if (plot.Garden.UserId != userGuid)
                return (null, ApiError.Create(403, Constant.Exception.Unauthorized));
            if (plot.PlantedFlower == null)
                return (null, ApiError.Create(400, Constant.Error.PlotEmpty));

            var flower = plot.PlantedFlower;
            var template = flower.FlowerTemplate;
            if (template == null) return (null, ApiError.Create(500, Constant.Error.HarvestFailed));
            var harvestedFlowerId = flower.Id;

            await _unitOfWork.BeginTransactionAsync();

            flower.IsDeleted = true;
            flower.DeletedAt = DateTime.UtcNow;
            _unitOfWork.UserGardens.UpdatePlantedFlower(flower);

            plot.PlantedFlowerId = null;
            _unitOfWork.UserGardens.UpdatePlot(plot);

            // Atomic currency increment via user update
            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user != null)
            {
                user.Currency += template.BasePrice;
                _unitOfWork.Users.Update(user);
            }

            await _unitOfWork.CommitAsync();

            var newCurrencyTotal = user?.Currency ?? 0;
            var reward = new HarvestRewardDto
            {
                PlotId = plotGuid,
                HarvestedFlowerId = harvestedFlowerId,
                RewardItems = new List<HarvestRewardItemDto>
                {
                    new() { ItemName = template.Name, Quantity = 1 }
                },
                NewCurrencyTotal = newCurrencyTotal
            };

            return (ApiResponse<HarvestRewardDto>.Create(reward, Constant.Success.FlowerHarvested), null);
        }
    }
}



