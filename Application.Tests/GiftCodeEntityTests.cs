using Application.Tests.TestSupport;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data;

namespace Application.Tests
{
    /// <summary>
    /// Phase 1 TDD tests for GiftCode domain entities and schema constraints.
    /// Tests verify:
    /// - Unique index on GiftCode.Code
    /// - Unique composite index on UserGiftCodeRedemption(UserId, GiftCodeId)
    /// - Cascade delete from GiftCode → GiftCodeReward
    /// - Concurrency check on GiftCode.TimesUsed
    /// - Basic multi-reward insert and reload functionality
    /// </summary>
    public class GiftCodeEntityTests : IDisposable
    {
        private readonly SqliteUnitOfWorkFactory _db;

        public GiftCodeEntityTests()
        {
            _db = new SqliteUnitOfWorkFactory();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        /// <summary>
        /// Test that the unique constraint on GiftCode.Code is enforced at the DB level.
        /// Attempting to insert two GiftCode rows with the same Code value should throw DbUpdateException.
        /// </summary>
        [Fact]
        public async Task UniqueCodeConstraint_SameCodeTwice_ThrowsDbUpdateException()
        {
            // Arrange
            var code = "SUMMER2026";
            var giftCode1 = new GiftCode
            {
                Id = Guid.NewGuid(),
                Code = code,
                ExpiryDate = DateTime.UtcNow.AddDays(30),
                UsageLimit = 100,
                TimesUsed = 0,
                IsActive = true
            };

            var giftCode2 = new GiftCode
            {
                Id = Guid.NewGuid(),
                Code = code, // Same code
                ExpiryDate = DateTime.UtcNow.AddDays(30),
                UsageLimit = 100,
                TimesUsed = 0,
                IsActive = true
            };

            // Act & Assert
            _db.Context.GiftCodes.Add(giftCode1);
            await _db.Context.SaveChangesAsync();

            _db.Context.GiftCodes.Add(giftCode2);
            await Assert.ThrowsAsync<DbUpdateException>(() => _db.Context.SaveChangesAsync());
        }

        /// <summary>
        /// Test that the unique composite index on UserGiftCodeRedemption(UserId, GiftCodeId) is enforced.
        /// Attempting to insert two redemption records for the same user and gift code should throw DbUpdateException.
        /// </summary>
        [Fact]
        public async Task UniqueUserGiftCodeRedemptionConstraint_SamePairTwice_ThrowsDbUpdateException()
        {
            // Arrange - Create a test user
            var user = new User("player@test.com", "player", "hash", "First", "Last") { Currency = 0 };
            var giftCode = new GiftCode
            {
                Id = Guid.NewGuid(),
                Code = "UNIQUE2026",
                ExpiryDate = DateTime.UtcNow.AddDays(30),
                UsageLimit = 100,
                TimesUsed = 0,
                IsActive = true
            };

            // Act - Create and save initial entities
            _db.Context.Users.Add(user);
            _db.Context.GiftCodes.Add(giftCode);
            await _db.Context.SaveChangesAsync();

            // Now attempt to create two redemptions for the same (UserId, GiftCodeId) pair
            var redemption1 = new UserGiftCodeRedemption
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                GiftCodeId = giftCode.Id,
                RedeemedAt = DateTime.UtcNow
            };

            var redemption2 = new UserGiftCodeRedemption
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                GiftCodeId = giftCode.Id,
                RedeemedAt = DateTime.UtcNow
            };

            // Assert
            _db.Context.UserGiftCodeRedemptions.Add(redemption1);
            await _db.Context.SaveChangesAsync();

            _db.Context.UserGiftCodeRedemptions.Add(redemption2);
            await Assert.ThrowsAsync<DbUpdateException>(() => _db.Context.SaveChangesAsync());
        }

        /// <summary>
        /// Test that TimesUsed has [ConcurrencyCheck] attribute enforcement.
        /// When two separate DbContext instances load the same GiftCode, and one increments/saves TimesUsed,
        /// the other should throw DbUpdateConcurrencyException on save.
        /// </summary>
        [Fact]
        public async Task ConcurrencyCheckOnTimesUsed_StaleWrite_ThrowsDbUpdateConcurrencyException()
        {
            // Arrange - Insert initial GiftCode with TimesUsed = 0
            var giftCodeId = Guid.NewGuid();
            var giftCode = new GiftCode
            {
                Id = giftCodeId,
                Code = "CONCUR2026",
                ExpiryDate = DateTime.UtcNow.AddDays(30),
                UsageLimit = 100,
                TimesUsed = 0,
                IsActive = true
            };

            _db.Context.GiftCodes.Add(giftCode);
            await _db.Context.SaveChangesAsync();

            // Create a second context pointing at the same SQLite connection, and load the row
            // BEFORE contextA's write — this is what makes contextB's tracked TimesUsed=0 stale.
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(((SqliteConnection)_db.Context.Database.GetDbConnection()))
                .Options;

            var contextB = new AppDbContext(options);
            var giftCodeB = await contextB.GiftCodes.FirstAsync(g => g.Id == giftCodeId);

            // Context A: load and commit first, advancing TimesUsed to 1 in the database.
            var contextA = _db.Context;
            var giftCodeA = await contextA.GiftCodes.FirstAsync(g => g.Id == giftCodeId);
            giftCodeA.TimesUsed = 1;
            await contextA.SaveChangesAsync(); // Context A's save succeeds

            // Context B now writes using its stale original TimesUsed=0 in the concurrency check —
            // the database row no longer matches, so this must throw.
            giftCodeB.TimesUsed = 2;

            // Act & Assert - contextB's save should throw due to concurrency conflict on TimesUsed
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => contextB.SaveChangesAsync());

            contextB.Dispose();
        }

        /// <summary>
        /// Test that cascade delete from GiftCode to GiftCodeReward is enforced.
        /// Deleting a GiftCode should automatically delete all its associated GiftCodeReward rows.
        /// </summary>
        [Fact]
        public async Task CascadeDeleteGiftCodeRewards_DeleteGiftCode_RemovesAllRewards()
        {
            // Arrange - Create a GiftCode with multiple rewards
            var giftCodeId = Guid.NewGuid();
            var giftCode = new GiftCode
            {
                Id = giftCodeId,
                Code = "CASCADE2026",
                ExpiryDate = DateTime.UtcNow.AddDays(30),
                UsageLimit = 100,
                TimesUsed = 0,
                IsActive = true,
                Rewards = new List<GiftCodeReward>
                {
                    new GiftCodeReward
                    {
                        Id = Guid.NewGuid(),
                        GiftCodeId = giftCodeId,
                        RewardType = RewardType.Currency,
                        RefId = null,
                        Quantity = 1000
                    },
                    new GiftCodeReward
                    {
                        Id = Guid.NewGuid(),
                        GiftCodeId = giftCodeId,
                        RewardType = RewardType.Item,
                        RefId = Guid.NewGuid(),
                        Quantity = 5
                    }
                }
            };

            _db.Context.GiftCodes.Add(giftCode);
            await _db.Context.SaveChangesAsync();

            // Act - Delete the GiftCode
            var loadedGiftCode = await _db.Context.GiftCodes.FirstAsync(g => g.Id == giftCodeId);
            _db.Context.GiftCodes.Remove(loadedGiftCode);
            await _db.Context.SaveChangesAsync();

            // Assert - All rewards should be gone
            var remainingRewards = await _db.Context.GiftCodeRewards
                .Where(r => r.GiftCodeId == giftCodeId)
                .ToListAsync();

            Assert.Empty(remainingRewards);
        }

        /// <summary>
        /// Test basic multi-reward insert and reload sanity.
        /// Insert one GiftCode with 3 GiftCodeReward lines (one Currency with RefId=null, two Items with RefIds),
        /// reload from fresh query, verify all rewards are present with correct types/RefIds/Quantities.
        /// </summary>
        [Fact]
        public async Task MultiRewardInsertAndReload_ThreeRewardsWithMixedTypes_AllRewardsPreserved()
        {
            // Arrange
            var giftCodeId = Guid.NewGuid();
            var itemRefId1 = Guid.NewGuid();
            var itemRefId2 = Guid.NewGuid();

            var giftCode = new GiftCode
            {
                Id = giftCodeId,
                Code = "MULTI2026",
                ExpiryDate = DateTime.UtcNow.AddDays(30),
                UsageLimit = 50,
                TimesUsed = 0,
                IsActive = true,
                Rewards = new List<GiftCodeReward>
                {
                    new GiftCodeReward
                    {
                        Id = Guid.NewGuid(),
                        GiftCodeId = giftCodeId,
                        RewardType = RewardType.Currency,
                        RefId = null,
                        Quantity = 5000
                    },
                    new GiftCodeReward
                    {
                        Id = Guid.NewGuid(),
                        GiftCodeId = giftCodeId,
                        RewardType = RewardType.Item,
                        RefId = itemRefId1,
                        Quantity = 10
                    },
                    new GiftCodeReward
                    {
                        Id = Guid.NewGuid(),
                        GiftCodeId = giftCodeId,
                        RewardType = RewardType.FlowerSeed,
                        RefId = itemRefId2,
                        Quantity = 3
                    }
                }
            };

            // Act - Insert and save
            _db.Context.GiftCodes.Add(giftCode);
            await _db.Context.SaveChangesAsync();

            // Reload from fresh query to verify persistence
            var reloadedGiftCode = await _db.Context.GiftCodes
                .Include(g => g.Rewards)
                .FirstAsync(g => g.Id == giftCodeId);

            // Assert
            Assert.NotNull(reloadedGiftCode);
            Assert.Equal("MULTI2026", reloadedGiftCode.Code);
            Assert.Equal(3, reloadedGiftCode.Rewards.Count);

            var currencyReward = reloadedGiftCode.Rewards.FirstOrDefault(r => r.RewardType == RewardType.Currency);
            Assert.NotNull(currencyReward);
            Assert.Null(currencyReward.RefId);
            Assert.Equal(5000, currencyReward.Quantity);

            var itemReward = reloadedGiftCode.Rewards.FirstOrDefault(r => r.RewardType == RewardType.Item);
            Assert.NotNull(itemReward);
            Assert.Equal(itemRefId1, itemReward.RefId);
            Assert.Equal(10, itemReward.Quantity);

            var flowerReward = reloadedGiftCode.Rewards.FirstOrDefault(r => r.RewardType == RewardType.FlowerSeed);
            Assert.NotNull(flowerReward);
            Assert.Equal(itemRefId2, flowerReward.RefId);
            Assert.Equal(3, flowerReward.Quantity);
        }
    }
}
