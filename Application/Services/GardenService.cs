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
        private readonly IDailyTaskService _dailyTaskService;

        public const int TotalPlots = 56;

        // (zoneId, requiredLevel, plotCount) — zones are contiguous blocks of plots ordered by PlotIndex
        private static readonly (string ZoneId, int RequiredLevel, int PlotCount)[] ZoneDefinitions =
        {
            ("zone_0", 1,  8),
            ("zone_1", 1,  8),
            ("zone_2", 3,  8),
            ("zone_3", 6,  8),
            ("zone_4", 9,  8),
            ("zone_5", 12, 8),
            ("zone_6", 15, 8),
        };

        private static List<ZoneStateDto> BuildZoneStates(List<Plot> orderedPlots, int userLevel)
        {
            var result = new List<ZoneStateDto>();
            int offset = 0;
            foreach (var (zoneId, requiredLevel, plotCount) in ZoneDefinitions)
            {
                result.Add(new ZoneStateDto
                {
                    ZoneId = zoneId,
                    IsUnlocked = userLevel >= requiredLevel,
                    RequiredLevel = requiredLevel,
                    PlotIds = orderedPlots.Skip(offset).Take(plotCount).Select(p => p.Id.ToString()).ToList()
                });
                offset += plotCount;
            }
            return result;
        }

        public GardenService(IUnitOfWork unitOfWork, IMapper mapper, IDailyTaskService dailyTaskService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _dailyTaskService = dailyTaskService;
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
                        Plots = Enumerable.Range(0, GardenService.TotalPlots)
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

            var existingIndices = garden.Plots.Select(p => p.PlotIndex).ToHashSet();
            if (existingIndices.Count < TotalPlots)
            {
                var missingPlots = Enumerable.Range(0, TotalPlots)
                    .Where(i => !existingIndices.Contains(i))
                    .Select(i => new Plot { GardenId = garden.Id, PlotIndex = i })
                    .ToList();
                await _unitOfWork.UserGardens.AddRangePlotsAsync(missingPlots);
                await _unitOfWork.CommitAsync();
                garden.Plots.AddRange(missingPlots);
            }

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            var userLevel = user?.Level ?? 1;

            var dto = _mapper.Map<GardenStateDto>(garden);
            dto.UserLevel = userLevel;
            dto.Zones = GardenService.BuildZoneStates(garden.Plots.OrderBy(p => p.PlotIndex).ToList(), userLevel);

            return (ApiResponse<GardenStateDto>.Create(dto, Constant.Success.GardenRetrieved), null);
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

            var seedAffected = await _unitOfWork.Inventories.DecrementQuantityIfPositiveAsync(seedItem.Id);
            if (seedAffected == 0)
                return (null, ApiError.Create(400, Constant.Error.FlowerTemplateNotInInventory));
            seedItem.Quantity -= 1;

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

            await _unitOfWork.BeginTransactionAsync();

            var affected = await _unitOfWork.Inventories.DecrementQuantityIfPositiveAsync(careItem.Id);
            if (affected == 0)
                return (null, ApiError.Create(400, Constant.Error.InsufficientItem));
            careItem.Quantity -= 1;

            flower.CurrentXp += careItem.Item.ReceivedExp;
            var now = DateTime.UtcNow;
            string careSubtype;
            switch (request.Action)
            {
                case CareAction.Water: flower.LastWateredAt = now; careSubtype = "water"; break;
                case CareAction.Fertilize: flower.LastFertilizedAt = now; careSubtype = "fertilize"; break;
                case CareAction.Pesticide: flower.LastPesticideAt = now; careSubtype = "pesticide"; break;
                default: careSubtype = ""; break;
            }
            _unitOfWork.UserGardens.UpdatePlantedFlower(flower);

            await _unitOfWork.CommitAsync();

            await _dailyTaskService.IncrementProgressAsync(userGuid, TaskType.GARDEN_CARE, careSubtype, 1);

            var updatedPlot = await _unitOfWork.UserGardens.GetPlotByIdWithFlowerAsync(plotGuid);
            if (updatedPlot == null) return (null, ApiError.Create(500, Constant.Error.PlotNotFound));
            var response = new CareResponseDto
            {
                UpdatedPlot = _mapper.Map<PlotDto>(updatedPlot),
                ConsumedItemId = careItem.ItemId ?? Guid.Empty,
                RemainingQuantity = careItem.Quantity,
                NewUserXP = null,
                NewUserLevel = null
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

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user != null)
            {
                user.CurrentXP += template.BasePrice;
                user.Level = LevelHelper.ComputeLevel(user.CurrentXP);
                _unitOfWork.Users.Update(user);
            }

            await _unitOfWork.CommitAsync();

            await _dailyTaskService.IncrementProgressAsync(userGuid, TaskType.HARVEST, null, 1);

            var reward = new HarvestRewardDto
            {
                PlotId = plotGuid,
                HarvestedFlowerId = harvestedFlowerId,
                RewardItems = new List<HarvestRewardItemDto>
                {
                    new() { ItemName = template.Name, Quantity = 1 }
                },
                NewCurrencyTotal = user?.Currency ?? 0,
                XpEarned = template.BasePrice,
                NewUserXP = user?.CurrentXP ?? 0,
                NewUserLevel = user?.Level ?? 1
            };

            return (ApiResponse<HarvestRewardDto>.Create(reward, Constant.Success.FlowerHarvested), null);
        }

        public async Task<(ApiResponse<DigUpRewardDto>? Success, ApiError? Error)> DigUpFlowerAsync(string userId, string plotId)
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
            var flowerTemplateId = flower.FlowerTemplateId;

            var inventory = await _unitOfWork.Inventories.GetByUserIdTrackedAsync(userGuid);
            if (inventory == null)
                return (null, ApiError.Create(404, Constant.Error.InventoryNotFound));

            await _unitOfWork.BeginTransactionAsync();

            flower.IsDeleted = true;
            flower.DeletedAt = DateTime.UtcNow;
            _unitOfWork.UserGardens.UpdatePlantedFlower(flower);

            plot.PlantedFlowerId = null;
            _unitOfWork.UserGardens.UpdatePlot(plot);

            var seedItem = await _unitOfWork.Inventories.GetInventoryItemByFlowerTemplateIdAsync(inventory.Id, flowerTemplateId);
            int newSeedQuantity;
            if (seedItem != null)
            {
                seedItem.Quantity += 1;
                _unitOfWork.Inventories.UpdateInventoryItem(seedItem);
                newSeedQuantity = seedItem.Quantity;
            }
            else
            {
                var newSeedItem = new InventoryItem
                {
                    InventoryId = inventory.Id,
                    FlowerTemplateId = flowerTemplateId,
                    Quantity = 1
                };
                await _unitOfWork.Inventories.AddInventoryItemAsync(newSeedItem);
                newSeedQuantity = 1;
            }

            await _unitOfWork.CommitAsync();

            var reward = new DigUpRewardDto
            {
                PlotId = plotGuid,
                ClearedFlowerTemplateId = flowerTemplateId,
                NewSeedQuantity = newSeedQuantity
            };

            return (ApiResponse<DigUpRewardDto>.Create(reward, Constant.Success.FlowerDugUp), null);
        }
    }
}




