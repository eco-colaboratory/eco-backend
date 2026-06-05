namespace Application.DTOs.User
{
    public class AdminUpdateUserRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public int? Currency { get; set; }
        public int? Level { get; set; }
        public DateTime? VitalityReadyAt { get; set; }
    }
}
