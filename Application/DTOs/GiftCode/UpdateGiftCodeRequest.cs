namespace Application.DTOs.GiftCode
{
    public class UpdateGiftCodeRequest
    {
        public string Code { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public int? UsageLimit { get; set; }
        public List<CreateGiftCodeRewardRequest> Rewards { get; set; } = new();
    }
}
