using Application.DTOs.Vitality;
using Application.Helpers;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;

namespace Application.Services
{
    public class VitalityService : IVitalityService
    {
        private const int CooldownHours = 6;
        private const int XpRewardAmount = 200;
        private const int CurrencyRewardAmount = 5;
        private const int WaterQuantityReward = 2;
        private const int FertilizerQuantityReward = 1;

        private readonly IUnitOfWork _unitOfWork;

        public VitalityService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(ApiResponse<VitalityStatusDto>? Success, ApiError? Error)> GetStatusAsync(string userId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));

            var now = DateTime.UtcNow;
            bool isReady = user.VitalityReadyAt == null || user.VitalityReadyAt <= now;
            int secondsUntilReady = isReady ? 0
                : (int)(user.VitalityReadyAt!.Value - now).TotalSeconds;

            var dto = new VitalityStatusDto
            {
                IsReady = isReady,
                SecondsUntilReady = secondsUntilReady,
                LastClaimUtc = user.VitalityReadyAt.HasValue
                    ? user.VitalityReadyAt.Value.AddHours(-CooldownHours)
                    : null
            };
            return (ApiResponse<VitalityStatusDto>.Create(dto, Constant.Success.VitalityStatusRetrieved), null);
        }

        public async Task<(ApiResponse<VitalityClaimResultDto>? Success, ApiError? Error)> ClaimAsync(string userId)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));

            var now = DateTime.UtcNow;
            if (user.VitalityReadyAt != null && user.VitalityReadyAt > now)
                return (null, ApiError.Create(400, Constant.Error.VitalityNotReady));

            var reward = RollReward();

            // Pre-validate item availability before opening transaction
            if (reward.Type == "item")
            {
                var (precheck, _) = await _unitOfWork.Items.GetItemsAsync(reward.ItemType!.Value, false, null, null, false, 1, 1);
                if (!precheck.Any())
                    return (null, ApiError.Create(500, Constant.Error.VitalityRewardItemNotFound));
            }

            await _unitOfWork.BeginTransactionAsync();

            if (reward.Type == "xp")
            {
                user.CurrentXP += XpRewardAmount;
                user.Level = LevelHelper.ComputeLevel(user.CurrentXP);
            }
            else if (reward.Type == "currency")
            {
                user.Currency += CurrencyRewardAmount;
            }
            else // item — item existence already confirmed above
            {
                var grantError = await GrantItemInTransactionAsync(userGuid, reward.ItemType!.Value, reward.Amount);
                if (grantError != null)
                {
                    await _unitOfWork.RollbackAsync();
                    return (null, grantError);
                }
            }

            user.VitalityReadyAt = now.AddHours(CooldownHours);
            _unitOfWork.Users.Update(user);

            var (_, hasConcurrencyConflict) = await _unitOfWork.TryCommitAsync();
            if (hasConcurrencyConflict)
                return (null, ApiError.Create(409, Constant.Error.VitalityAlreadyClaimed));

            var result = new VitalityClaimResultDto
            {
                RewardType = reward.Type,
                RewardAmount = reward.Amount,
                RewardItemName = reward.ItemName,
                NewCurrencyTotal = user.Currency,
                NewUserXP = user.CurrentXP,
                NewUserLevel = user.Level
            };
            return (ApiResponse<VitalityClaimResultDto>.Create(result, Constant.Success.VitalityClaimed), null);
        }

        private static (string Type, int Amount, ItemType? ItemType, string? ItemName) RollReward()
        {
            var roll = Random.Shared.NextDouble();
            if (roll < 0.40)
                return ("xp", XpRewardAmount, null, null);
            if (roll < 0.80)
            {
                bool giveWater = Random.Shared.NextDouble() < 0.5;
                return giveWater
                    ? ("item", WaterQuantityReward, ItemType.WATER, "Water")
                    : ("item", FertilizerQuantityReward, ItemType.FERTILIZER, "Fertilizer");
            }
            return ("currency", CurrencyRewardAmount, null, null);
        }

        private async Task<ApiError?> GrantItemInTransactionAsync(Guid userId, ItemType itemType, int quantity)
        {
            var (items, _) = await _unitOfWork.Items.GetItemsAsync(itemType, false, null, null, false, 1, 1);
            var item = items.FirstOrDefault();
            if (item == null)
                return ApiError.Create(500, Constant.Error.VitalityRewardItemNotFound);

            var inventory = await _unitOfWork.Inventories.GetByUserIdTrackedAsync(userId);
            if (inventory == null)
            {
                inventory = new UserInventory { UserId = userId };
                await _unitOfWork.Inventories.AddAsync(inventory);
            }

            var existing = await _unitOfWork.Inventories.GetInventoryItemByItemIdAsync(inventory.Id, item.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
                _unitOfWork.Inventories.UpdateInventoryItem(existing);
            }
            else
            {
                await _unitOfWork.Inventories.AddInventoryItemAsync(new InventoryItem
                {
                    InventoryId = inventory.Id,
                    ItemId = item.Id,
                    Quantity = quantity
                });
            }
            return null;
        }
    }
}
