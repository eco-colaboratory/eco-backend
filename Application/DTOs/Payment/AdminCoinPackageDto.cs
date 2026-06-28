namespace Application.DTOs.Payment
{
    public class AdminCoinPackageDto
    {
        public string Id { get; set; } = string.Empty;
        public int PriceVnd { get; set; }
        public int CoinAmount { get; set; }
        public bool IsActive { get; set; }
    }
}
