using Domain.Enums;

namespace Application.DTOs.GiftCode
{
    /// <summary>
    /// Request DTO for creating a gift code. Phase 2 stub for TDD.
    /// </summary>
    public class CreateGiftCodeRequest
    {
        public string Code { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public int? UsageLimit { get; set; }
        public List<CreateGiftCodeRewardRequest> Rewards { get; set; } = new();
    }

    public class CreateGiftCodeRewardRequest
    {
        public RewardType RewardType { get; set; }
        public Guid? RefId { get; set; }
        public int Quantity { get; set; }
    }
}
