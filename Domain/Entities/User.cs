using Domain.Abstraction;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string HashedPassword { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Player;
        public int Currency { get; set; } = 0;
        public int Level { get; set; } = 1;
        public int CurrentXP { get; set; } = 0;
        public bool IsBanned { get; set; } = false;

        [ConcurrencyCheck]
        public DateTime? VitalityReadyAt { get; set; } = null;

        public int LoginStreak { get; set; } = 0;
        [ConcurrencyCheck]
        public DateTime? LastLoginDate { get; set; } = null;
        public int AvatarIndex { get; set; } = 0;
        public int CharacterIndex { get; set; } = 0;
        public string OwnedCharacterIndices { get; set; } = "[]";
        public bool HasSelectedInitialCharacter { get; set; } = false;

        public Guid UserInventoryId { get; set; }
        public UserInventory UserInventory { get; set; } = null!;
        public List<RefreshToken> RefreshTokens { get; set; } = new();
        public List<PlantedFlower> PlantedFlowers { get; set; } = new();
        public List<UserGarden> UserGardens { get; set; } = new();
        public List<FocusSession> FocusSessions { get; set; } = new();
        private User() { }
        public User(string email, string username, string hashedPassword, string firstName, string lastName, UserRole role = UserRole.Player)
        {
            Email = email;
            Username = username;
            HashedPassword = hashedPassword;
            FirstName = firstName;
            LastName = lastName;
            Role = role;
        }
    }
}
