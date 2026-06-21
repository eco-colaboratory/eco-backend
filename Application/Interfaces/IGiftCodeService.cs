using Application.DTOs.GiftCode;
using Application.Helpers;

namespace Application.Interfaces
{
    /// <summary>
    /// Service interface for gift code operations. Phase 2 stub for TDD.
    /// </summary>
    public interface IGiftCodeService
    {
        /// <summary>
        /// Redeem a gift code for the authenticated user.
        /// Returns tuple of (Success, Error) following DailyTaskService pattern.
        /// </summary>
        Task<(ApiResponse<GiftCodeRedeemResultDto>? Success, ApiError? Error)> RedeemAsync(string userId, string code);

        /// <summary>
        /// Admin: create a new gift code with rewards.
        /// Validates Code uniqueness, non-empty Rewards, and RefId existence before insert.
        /// </summary>
        Task<(ApiResponse<GiftCodeDto>? Success, ApiError? Error)> CreateGiftCodeAsync(CreateGiftCodeRequest request);

        /// <summary>
        /// Admin: update an existing gift code's Code/ExpiryDate/UsageLimit/Rewards (full replace).
        /// Re-validates Code uniqueness (excluding itself) and Reward RefId existence, same as create.
        /// </summary>
        Task<(ApiResponse<GiftCodeDto>? Success, ApiError? Error)> UpdateGiftCodeAsync(Guid id, UpdateGiftCodeRequest request);

        /// <summary>
        /// Admin: delete a gift code (cascades to rewards and redemptions).
        /// </summary>
        Task<(ApiResponse<GiftCodeIdDto>? Success, ApiError? Error)> DeleteGiftCodeAsync(Guid id);

        /// <summary>
        /// Admin: toggle IsActive flag only (does not change ExpiryDate/UsageLimit/TimesUsed).
        /// </summary>
        Task<(ApiResponse<ToggleGiftCodeActiveResponse>? Success, ApiError? Error)> ToggleGiftCodeActiveAsync(Guid id, bool isActive);

        /// <summary>
        /// Admin: paginated list of all gift codes including rewards.
        /// </summary>
        Task<(ApiResponse<GiftCodeListResponse>? Success, ApiError? Error)> GetAllAsync(int page, int pageSize);

        /// <summary>
        /// Admin: get a single gift code with rewards by id. Returns null if not found.
        /// </summary>
        Task<(ApiResponse<GiftCodeDto>? Success, ApiError? Error)> GetByIdAsync(Guid id);
    }
}
