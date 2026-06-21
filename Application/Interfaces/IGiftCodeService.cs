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
        /// Admin: delete a gift code (cascades to rewards and redemptions).
        /// </summary>
        Task<(ApiResponse<GiftCodeIdDto>? Success, ApiError? Error)> DeleteGiftCodeAsync(Guid id);

        /// <summary>
        /// Admin: toggle IsActive flag only (does not change ExpiryDate/UsageLimit/TimesUsed).
        /// </summary>
        Task<(ApiResponse<ToggleGiftCodeActiveResponse>? Success, ApiError? Error)> ToggleGiftCodeActiveAsync(Guid id, bool isActive);
    }
}
