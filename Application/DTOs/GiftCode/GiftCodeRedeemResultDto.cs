using Domain.Enums;

namespace Application.DTOs.GiftCode
{
    /// <summary>
    /// Response DTO for redeeming a gift code. Phase 2 stub for TDD.
    /// </summary>
    public class GiftCodeRedeemResultDto
    {
        public int NewCurrencyTotal { get; set; }
        public List<GrantedRewardDto> GrantedRewards { get; set; } = new();
    }

    public class GrantedRewardDto
    {
        public RewardType RewardType { get; set; }
        public Guid? RefId { get; set; }
        public int Quantity { get; set; }
    }

    public class RedeemCodeRequest
    {
        public string Code { get; set; } = string.Empty;
    }
}
