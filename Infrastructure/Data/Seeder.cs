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
                };
                context.Users.AddRange(users);
                await context.SaveChangesAsync();
            }
        }
    }
}
