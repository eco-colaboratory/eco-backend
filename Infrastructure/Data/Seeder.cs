using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Application.Helpers;

namespace Infrastructure.Data
{
    public class Seeder
    {
        // Stable GUIDs — must match DailyTaskService.gd TASK_IDS in Godot client.
        // See docs/daily-task/task-stable-ids.md
        private static readonly List<DailyTaskDefinition> _taskDefinitions = new()
        {
            new() { Id = Guid.Parse("a0000000-da11-0001-0001-000000000001"), Title = "Tưới cây 3 lần",          Type = TaskType.GARDEN_CARE,   ActionSubtype = "water",      Target = 3,  Cycle = TaskCycle.DAILY,  RewardCurrency = 50,  RewardXP = 20 },
            new() { Id = Guid.Parse("a0000000-da11-0001-0001-000000000002"), Title = "Bón phân 2 lần",           Type = TaskType.GARDEN_CARE,   ActionSubtype = "fertilize",  Target = 2,  Cycle = TaskCycle.DAILY,  RewardCurrency = 30,  RewardXP = 15 },
            new() { Id = Guid.Parse("a0000000-da11-0001-0001-000000000003"), Title = "Thu hoạch 2 bông hoa",     Type = TaskType.HARVEST,       ActionSubtype = null,         Target = 2,  Cycle = TaskCycle.DAILY,  RewardCurrency = 100, RewardXP = 50 },
            new() { Id = Guid.Parse("a0000000-da11-0001-0001-000000000004"), Title = "Hoàn thành 1 phiên Focus", Type = TaskType.FOCUS_SESSION, ActionSubtype = null,         Target = 1,  Cycle = TaskCycle.DAILY,  RewardCurrency = 80,  RewardXP = 40 },
            new() { Id = Guid.Parse("a0000000-da11-0001-0001-000000000005"), Title = "Online 30 phút",           Type = TaskType.ONLINE_TIME,   ActionSubtype = null,         Target = 30, Cycle = TaskCycle.DAILY,  RewardCurrency = 20,  RewardXP = 10 },
            new() { Id = Guid.Parse("a0000000-da11-0002-0001-000000000001"), Title = "Chăm sóc cây 10 lần",      Type = TaskType.GARDEN_CARE,   ActionSubtype = null,         Target = 10, Cycle = TaskCycle.WEEKLY, RewardCurrency = 200, RewardXP = 80 },
            new() { Id = Guid.Parse("a0000000-da11-0002-0001-000000000002"), Title = "Thu hoạch 5 bông hoa",     Type = TaskType.HARVEST,       ActionSubtype = null,         Target = 5,  Cycle = TaskCycle.WEEKLY, RewardCurrency = 300, RewardXP = 120 },
            new() { Id = Guid.Parse("a0000000-da11-0002-0001-000000000003"), Title = "Hoàn thành 3 phiên Focus", Type = TaskType.FOCUS_SESSION, ActionSubtype = null,         Target = 3,  Cycle = TaskCycle.WEEKLY, RewardCurrency = 250, RewardXP = 100 },
        };

        // 10 coin = 1.000d, no bonus tiers for MVP.
        private static readonly List<CoinPackage> _coinPackages = new()
        {
            new() { PriceVnd = 20000,  CoinAmount = 200 },
            new() { PriceVnd = 50000,  CoinAmount = 500 },
            new() { PriceVnd = 100000, CoinAmount = 1000 },
            new() { PriceVnd = 200000, CoinAmount = 2000 },
        };

        public static async Task SeedAsync(AppDbContext db)
        {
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

            var tasksExist = await db.DailyTaskDefinitions.AnyAsync();
            if (!tasksExist)
            {
                await db.DailyTaskDefinitions.AddRangeAsync(_taskDefinitions);
                await db.SaveChangesAsync();
                Console.WriteLine($"Daily task definitions seeded ({_taskDefinitions.Count} tasks).");
            }

            var coinPackagesExist = await db.CoinPackages.AnyAsync();
            if (!coinPackagesExist)
            {
                await db.CoinPackages.AddRangeAsync(_coinPackages);
                await db.SaveChangesAsync();
                Console.WriteLine($"Coin packages seeded ({_coinPackages.Count} packages).");
            }
        }
    }
}
