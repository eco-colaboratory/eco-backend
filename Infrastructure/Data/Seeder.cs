using System;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Application.Helpers;

namespace Infrastructure.Data
{
    public class Seeder
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            // Check if admin already exists by username
            var adminExists = await db.Users.AnyAsync(u => u.Username == "ecoadmin");
            if (!adminExists)
            {
                var adminUser = new User(
                    email: "admin@ecogame.com",
                    username: "ecoadmin",
                    hashedPassword: PasswordHasher.HashPassword("ecoadmin"),
                    firstName: "Eco",
                    lastName: "Admin",
                    role: UserRole.Admin
                );
                adminUser.UserInventory = new UserInventory();

                await db.Users.AddAsync(adminUser);
                await db.SaveChangesAsync();
                Console.WriteLine("Admin account (ecoadmin) seeded successfully.");
            }
        }
    }
}
