using Application.DTOs.GiftCode;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;

namespace Application.Services
{
    /// <summary>
    /// Service for gift code operations: player redemption and admin CRUD.
    /// </summary>
    public class GiftCodeService : IGiftCodeService
    {
        private const int MaxRedeemAttempts = 5;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GiftCodeService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<GiftCodeRedeemResultDto>? Success, ApiError? Error)> RedeemAsync(string userId, string code)
        {
            if (!Guid.TryParse(userId, out var userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var normalizedCode = code.Trim().ToUpperInvariant();

            for (int attempt = 1; attempt <= MaxRedeemAttempts; attempt++)
            {
                var giftCode = await _unitOfWork.GiftCodes.GetByCodeAsync(normalizedCode);
                if (giftCode == null)
                    return (null, ApiError.Create(404, Constant.Error.GiftCodeNotFound));

                if (!giftCode.IsActive)
                    return (null, ApiError.Create(400, Constant.Error.GiftCodeInactive));

                if (giftCode.ExpiryDate < DateTime.UtcNow)
                    return (null, ApiError.Create(400, Constant.Error.GiftCodeExpired));

                if (await _unitOfWork.UserGiftCodeRedemptions.ExistsAsync(userGuid, giftCode.Id))
                    return (null, ApiError.Create(409, Constant.Error.GiftCodeAlreadyRedeemed));

                if (giftCode.UsageLimit.HasValue && giftCode.TimesUsed >= giftCode.UsageLimit.Value)
                    return (null, ApiError.Create(409, Constant.Error.GiftCodeQuotaExceeded));

                var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
                if (user == null)
                    return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

                await _unitOfWork.BeginTransactionAsync();

                giftCode.TimesUsed += 1;

                var grantedRewards = new List<GrantedRewardDto>();
                foreach (var reward in giftCode.Rewards)
                {
                    grantedRewards.Add(new GrantedRewardDto
                    {
                        RewardType = reward.RewardType,
                        RefId = reward.RefId,
                        Quantity = reward.Quantity,
                    });

                    if (reward.RewardType == RewardType.Currency)
                    {
                        user.Currency += reward.Quantity;
                        continue;
                    }

                    await ApplyInventoryRewardAsync(userGuid, reward);
                }

                await _unitOfWork.UserGiftCodeRedemptions.AddAsync(new UserGiftCodeRedemption
                {
                    UserId = userGuid,
                    GiftCodeId = giftCode.Id,
                    RedeemedAt = DateTime.UtcNow,
                });

                (int Rows, bool HasConcurrencyConflict) commitResult;
                try
                {
                    commitResult = await _unitOfWork.TryCommitAsync();
                }
                catch (Exception)
                {
                    if (await _unitOfWork.UserGiftCodeRedemptions.ExistsAsync(userGuid, giftCode.Id))
                        return (null, ApiError.Create(409, Constant.Error.GiftCodeAlreadyRedeemed));
                    throw;
                }

                if (commitResult.HasConcurrencyConflict)
                    continue;

                return (ApiResponse<GiftCodeRedeemResultDto>.Create(new GiftCodeRedeemResultDto
                {
                    NewCurrencyTotal = user.Currency,
                    GrantedRewards = grantedRewards,
                }, Constant.Success.GiftCodeRedeemed), null);
            }

            return (null, ApiError.Create(409, Constant.Error.GiftCodeRedeemConflict));
        }

        public async Task<(ApiResponse<GiftCodeDto>? Success, ApiError? Error)> CreateGiftCodeAsync(CreateGiftCodeRequest request)
        {
            var normalizedCode = request.Code.Trim().ToUpperInvariant();

            var existing = await _unitOfWork.GiftCodes.GetByCodeAsync(normalizedCode);
            if (existing != null)
                return (null, ApiError.Create(409, Constant.Error.GiftCodeAlreadyExists));

            if (request.Rewards.Count == 0)
                return (null, ApiError.Create(400, Constant.Error.GiftCodeRewardsRequired));

            foreach (var reward in request.Rewards)
            {
                bool valid = reward.RewardType switch
                {
                    RewardType.Currency => true,
                    RewardType.Item => reward.RefId.HasValue && await _unitOfWork.Items.GetByIdAsync(reward.RefId.Value) != null,
                    RewardType.FlowerSeed => reward.RefId.HasValue && await _unitOfWork.FlowerTemplates.GetByIdAsync(reward.RefId.Value) != null,
                    RewardType.Decor => reward.RefId.HasValue && await _unitOfWork.Decors.GetByIdAsync(reward.RefId.Value) != null,
                    _ => false,
                };

                if (!valid)
                    return (null, ApiError.Create(400, Constant.Error.GiftCodeRewardRefIdInvalid));
            }

            var giftCode = new GiftCode
            {
                Code = normalizedCode,
                ExpiryDate = request.ExpiryDate,
                UsageLimit = request.UsageLimit,
            };
            giftCode.Rewards = request.Rewards.Select(r => new GiftCodeReward
            {
                GiftCodeId = giftCode.Id,
                RewardType = r.RewardType,
                RefId = r.RefId,
                Quantity = r.Quantity,
            }).ToList();

            await _unitOfWork.GiftCodes.AddAsync(giftCode);
            await _unitOfWork.CommitAsync();

            return (ApiResponse<GiftCodeDto>.Create(_mapper.Map<GiftCodeDto>(giftCode), Constant.Success.GiftCodeCreated), null);
        }

        public async Task<(ApiResponse<GiftCodeDto>? Success, ApiError? Error)> UpdateGiftCodeAsync(Guid id, UpdateGiftCodeRequest request)
        {
            var giftCode = await _unitOfWork.GiftCodes.GetByIdWithRewardsAsync(id);
            if (giftCode == null)
                return (null, ApiError.Create(404, Constant.Error.GiftCodeNotFound));

            var normalizedCode = request.Code.Trim().ToUpperInvariant();

            var existing = await _unitOfWork.GiftCodes.GetByCodeAsync(normalizedCode);
            if (existing != null && existing.Id != id)
                return (null, ApiError.Create(409, Constant.Error.GiftCodeAlreadyExists));

            if (request.Rewards.Count == 0)
                return (null, ApiError.Create(400, Constant.Error.GiftCodeRewardsRequired));

            foreach (var reward in request.Rewards)
            {
                bool valid = reward.RewardType switch
                {
                    RewardType.Currency => true,
                    RewardType.Item => reward.RefId.HasValue && await _unitOfWork.Items.GetByIdAsync(reward.RefId.Value) != null,
                    RewardType.FlowerSeed => reward.RefId.HasValue && await _unitOfWork.FlowerTemplates.GetByIdAsync(reward.RefId.Value) != null,
                    RewardType.Decor => reward.RefId.HasValue && await _unitOfWork.Decors.GetByIdAsync(reward.RefId.Value) != null,
                    _ => false,
                };

                if (!valid)
                    return (null, ApiError.Create(400, Constant.Error.GiftCodeRewardRefIdInvalid));
            }

            giftCode.Code = normalizedCode;
            giftCode.ExpiryDate = request.ExpiryDate;
            giftCode.UsageLimit = request.UsageLimit;

            giftCode.Rewards.Clear();
            foreach (var r in request.Rewards)
            {
                giftCode.Rewards.Add(new GiftCodeReward
                {
                    GiftCodeId = giftCode.Id,
                    RewardType = r.RewardType,
                    RefId = r.RefId,
                    Quantity = r.Quantity,
                });
            }

            await _unitOfWork.CommitAsync();

            return (ApiResponse<GiftCodeDto>.Create(_mapper.Map<GiftCodeDto>(giftCode), Constant.Success.GiftCodeUpdated), null);
        }

        public async Task<(ApiResponse<GiftCodeIdDto>? Success, ApiError? Error)> DeleteGiftCodeAsync(Guid id)
        {
            var giftCode = await _unitOfWork.GiftCodes.GetByIdAsync(id);
            if (giftCode == null)
                return (null, ApiError.Create(404, Constant.Error.GiftCodeNotFound));

            _unitOfWork.GiftCodes.Delete(giftCode);
            await _unitOfWork.CommitAsync();

            return (ApiResponse<GiftCodeIdDto>.Create(new GiftCodeIdDto { Id = id }, Constant.Success.GiftCodeDeleted), null);
        }

        public async Task<(ApiResponse<ToggleGiftCodeActiveResponse>? Success, ApiError? Error)> ToggleGiftCodeActiveAsync(Guid id, bool isActive)
        {
            var giftCode = await _unitOfWork.GiftCodes.GetByIdAsync(id);
            if (giftCode == null)
                return (null, ApiError.Create(404, Constant.Error.GiftCodeNotFound));

            giftCode.IsActive = isActive;
            await _unitOfWork.CommitAsync();

            return (ApiResponse<ToggleGiftCodeActiveResponse>.Create(new ToggleGiftCodeActiveResponse
            {
                Id = giftCode.Id,
                IsActive = giftCode.IsActive,
            }, Constant.Success.GiftCodeToggled), null);
        }

        public async Task<(ApiResponse<GiftCodeListResponse>? Success, ApiError? Error)> GetAllAsync(int page, int pageSize)
        {
            pageSize = Math.Min(pageSize, Constant.Pagination.MaxPageSize);
            var (items, totalCount) = await _unitOfWork.GiftCodes.GetAllPagedAsync(page, pageSize);
            return (ApiResponse<GiftCodeListResponse>.Create(new GiftCodeListResponse
            {
                Items = _mapper.Map<List<GiftCodeDto>>(items),
                Pagination = new PaginationMeta(totalCount, pageSize, page),
            }, Constant.Success.GiftCodeFetched), null);
        }

        public async Task<(ApiResponse<GiftCodeDto>? Success, ApiError? Error)> GetByIdAsync(Guid id)
        {
            var giftCode = await _unitOfWork.GiftCodes.GetByIdWithRewardsAsync(id);
            if (giftCode == null)
                return (null, ApiError.Create(404, Constant.Error.GiftCodeNotFound));

            return (ApiResponse<GiftCodeDto>.Create(_mapper.Map<GiftCodeDto>(giftCode), Constant.Success.GiftCodeFetched), null);
        }

        private async Task ApplyInventoryRewardAsync(Guid userId, GiftCodeReward reward)
        {
            var inventory = await _unitOfWork.Inventories.GetByUserIdTrackedAsync(userId);
            if (inventory == null)
            {
                inventory = new UserInventory { UserId = userId };
                await _unitOfWork.Inventories.AddAsync(inventory);
            }

            InventoryItem? existing = reward.RewardType switch
            {
                RewardType.Item => await _unitOfWork.Inventories.GetInventoryItemByItemIdAsync(inventory.Id, reward.RefId!.Value),
                RewardType.FlowerSeed => await _unitOfWork.Inventories.GetInventoryItemByFlowerTemplateIdAsync(inventory.Id, reward.RefId!.Value),
                RewardType.Decor => await _unitOfWork.Inventories.GetInventoryItemByDecorIdAsync(inventory.Id, reward.RefId!.Value),
                _ => null,
            };

            if (existing != null)
            {
                existing.Quantity += reward.Quantity;
                _unitOfWork.Inventories.UpdateInventoryItem(existing);
                return;
            }

            await _unitOfWork.Inventories.AddInventoryItemAsync(new InventoryItem
            {
                InventoryId = inventory.Id,
                ItemId = reward.RewardType == RewardType.Item ? reward.RefId : null,
                FlowerTemplateId = reward.RewardType == RewardType.FlowerSeed ? reward.RefId : null,
                DecorId = reward.RewardType == RewardType.Decor ? reward.RefId : null,
                Quantity = reward.Quantity,
            });
        }
    }
}
