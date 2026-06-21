using Application.Helpers;
using Domain.Enums;

namespace Application.DTOs.GiftCode
{
    /// <summary>
    /// DTO for GiftCode. Phase 2 stub for TDD.
    /// </summary>
    public class GiftCodeDto
    {
        public string Id { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public int? UsageLimit { get; set; }
        public int TimesUsed { get; set; }
        public bool IsActive { get; set; }
        public List<GiftCodeRewardDto> Rewards { get; set; } = new();
    }

    public class GiftCodeRewardDto
    {
        public RewardType RewardType { get; set; }
        public Guid? RefId { get; set; }
        public int Quantity { get; set; }
    }

    public class GiftCodeIdDto
    {
        public Guid Id { get; set; }
    }

    public class ToggleGiftCodeActiveRequest
    {
        public bool IsActive { get; set; }
    }

    public class ToggleGiftCodeActiveResponse
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }

    public class GiftCodeListResponse
    {
        public List<GiftCodeDto> Items { get; set; } = new();
        public PaginationMeta Pagination { get; set; } = null!;
    }
}
