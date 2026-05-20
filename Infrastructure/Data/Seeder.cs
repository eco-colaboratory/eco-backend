using Application.Helpers;
using Domain.Entities;
using Domain.Enums;

namespace Infrastructure.Data
{
    public class Seeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            //1. seed users
            if (!context.Users.Any())
            {
                var users = new List<User>
                {
                    new User("", "superadmin", PasswordHasher.HashPassword("superadmin"), "super", "admin", UserRole.SuperAdmin),
                    new User("", "admin", PasswordHasher.HashPassword("admin"), "admin", "1", UserRole.Admin),
                    //add 10 players
                    new User("", "player1", PasswordHasher.HashPassword("player1"), "player", "1", UserRole.Player),
                    new User("", "player2", PasswordHasher.HashPassword("player2"), "player", "2", UserRole.Player),
                    new User("", "player3", PasswordHasher.HashPassword("player3"), "player", "3", UserRole.Player),
                    new User("", "player4", PasswordHasher.HashPassword("player4"), "player", "4", UserRole.Player),
                    new User("", "player5", PasswordHasher.HashPassword("player5"), "player", "5", UserRole.Player),
                    new User("", "player6", PasswordHasher.HashPassword("player6"), "player", "6", UserRole.Player),
                    new User("", "player7", PasswordHasher.HashPassword("player7"), "player", "7", UserRole.Player),
                    new User("", "player8", PasswordHasher.HashPassword("player8"), "player", "8", UserRole.Player),
                    new User("", "player9", PasswordHasher.HashPassword("player9"), "player", "9", UserRole.Player),
                    new User("", "player10", PasswordHasher.HashPassword("player10"), "player", "10", UserRole.Player),
                };
                context.Users.AddRange(users);
                await context.SaveChangesAsync();
            }

        }
    }
}
