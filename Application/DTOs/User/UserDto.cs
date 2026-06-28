using System;
using System.Collections.Generic;

namespace Application.DTOs.User
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int Currency { get; set; }
        public int Level { get; set; }
        public int CurrentXp { get; set; }
        public bool IsBanned { get; set; }
        public DateTime? VitalityReadyAt { get; set; }
        public int LoginStreak { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int AvatarIndex { get; set; }
        public int CharacterIndex { get; set; }
        public List<int> OwnedCharacters { get; set; } = new();
        public bool HasSelectedInitialCharacter { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
