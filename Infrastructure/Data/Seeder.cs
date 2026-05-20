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
                    new User("", "player11", PasswordHasher.HashPassword("player11"), "player", "11", UserRole.Player),
                    new User("", "player12", PasswordHasher.HashPassword("player12"), "player", "12", UserRole.Player),
                    new User("", "player13", PasswordHasher.HashPassword("player13"), "player", "13", UserRole.Player),
                    new User("", "player14", PasswordHasher.HashPassword("player14"), "player", "14", UserRole.Player),
                };
                context.Users.AddRange(users);
                await context.SaveChangesAsync();
            }

            //2. seed decors
            if (!context.Decors.Any())
            {
                var decors = new List<Decor>
                {
                    new Decor("Wooden Bench", 100, ""),
                    new Decor("Stone Fountain", 500, ""),
                    new Decor("Garden Gnome", 50, ""),
                    new Decor("Flower Pot", 20, ""),
                    new Decor("Bird Bath", 200, ""),
                };
                context.Decors.AddRange(decors);
                await context.SaveChangesAsync();
            }

            //3. seed Synergies
            if (!context.Synergies.Any())
            {
                var synergies = new List<Synergy>
                {
                    new Synergy("Nature's Harmony", 10, 3),
                    new Synergy("Architect's Vision", 15, 1),
                    new Synergy("Artistic Flair", 20, 4),
                    new Synergy("Resourceful Mind", 30, 2),
                };
                context.Synergies.AddRange(synergies);
                await context.SaveChangesAsync();
            }

            //4. seed flower templates
            if (!context.FlowerTemplates.Any())
            {
                var flowerTemplates = new List<FlowerTemplate>
                {
                    new FlowerTemplate("Rose", 10, "", context.Synergies.FirstOrDefault(s => s.Name == "Nature's Harmony")?.Id),
                    new FlowerTemplate("Tulip", 15, "", context.Synergies.FirstOrDefault(s => s.Name == "Nature's Harmony")?.Id),
                    new FlowerTemplate("Daisy", 5, "", context.Synergies.FirstOrDefault(s => s.Name == "Artistic Flair")?.Id),
                    new FlowerTemplate("Sunflower", 20, "", context.Synergies.FirstOrDefault(s => s.Name == "Artistic Flair")?.Id),
                };
                context.FlowerTemplates.AddRange(flowerTemplates);
                await context.SaveChangesAsync();
            }

            //5. seed items
            if (!context.Items.Any())
            {
                var items = new List<Item>
                {
                    new Item("Watering Can", 50, "", 10, ItemType.WATER, 5 ),
                    new Item("Fertilizer", 100, "", 20, ItemType.FERTILIZER, 10),
                    new Item("Pesticide", 150, "", 30, ItemType.PESTICIDE, 15),
                    new Item("Super Watering Can", 200, "", 5, ItemType.WATER, 10),
                    new Item("Super Fertilizer", 300, "", 10, ItemType.FERTILIZER, 20),
                    new Item("Super Pesticide", 400, "", 15, ItemType.PESTICIDE, 30),
                };
                context.Items.AddRange(items);
                await context.SaveChangesAsync();
            }
        }
    }
}
