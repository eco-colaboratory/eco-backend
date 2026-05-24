namespace Application.DTOs.User
{
    public class AdminCreateUserRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string Password { get; set; } = string.Empty;
        public int? Currency { get; set; }
        public int? Level { get; set; }
    }
}
