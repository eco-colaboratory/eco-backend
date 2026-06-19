namespace Application.DTOs.Payment
{
    public class CreateOrderResultDto
    {
        public long OrderCode { get; set; }
        public string CheckoutUrl { get; set; } = string.Empty;
        public long ExpiresAtUnix { get; set; }
    }
}
