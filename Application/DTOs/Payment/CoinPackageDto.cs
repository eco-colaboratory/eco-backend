namespace Application.DTOs.Payment
{
    public class CoinPackageDto
    {
        public string Id { get; set; } = string.Empty;
        public int PriceVnd { get; set; }
        public int CoinAmount { get; set; }
    }
}
