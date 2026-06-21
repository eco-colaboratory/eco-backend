namespace Application.DTOs.Payment
{
    public class OrderStatusDto
    {
        public long OrderCode { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? CurrentCurrency { get; set; }
    }
}
