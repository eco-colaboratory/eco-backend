namespace Application.DTOs.User
{
    public class AdminTopUpCoinRequest
    {
        public string Email { get; set; } = string.Empty;
        public int Amount { get; set; }
    }
}
