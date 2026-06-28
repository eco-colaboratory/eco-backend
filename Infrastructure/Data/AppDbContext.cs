using Domain.Entities;

using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Synergy> Synergies { get; set; }
        public DbSet<FlowerTemplate> FlowerTemplates { get; set; }
        public DbSet<PlantedFlower> PlantedFlowers { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Decor> Decors { get; set; }
        public DbSet<UserGarden> UserGardens { get; set; }
        public DbSet<UserInventory> UserInventories { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<Plot> Plots { get; set; }
        public DbSet<FocusSession> FocusSessions { get; set; }
        public DbSet<DailyTaskDefinition> DailyTaskDefinitions { get; set; }
        public DbSet<UserTaskProgress> UserTaskProgresses { get; set; }
        public DbSet<ApiConfig> ApiConfigs { get; set; }
        public DbSet<UserDecoPlacement> UserDecoPlacemens { get; set; }
        public DbSet<RewardTierConfig> RewardTierConfigs { get; set; }
        public DbSet<CoinPackage> CoinPackages { get; set; }
        public DbSet<PaymentOrder> PaymentOrders { get; set; }
        public DbSet<GameTip> GameTips { get; set; }
        public DbSet<GiftCode> GiftCodes { get; set; }
        public DbSet<GiftCodeReward> GiftCodeRewards { get; set; }
        public DbSet<UserGiftCodeRedemption> UserGiftCodeRedemptions { get; set; }
        public DbSet<CharacterConfig> CharacterConfigs { get; set; }
        //public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
               .HasKey(u => u.Id);

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<RefreshToken>()
                .HasKey(rt => rt.Id);


            modelBuilder.Entity<Item>()
                .Property(i => i.Type)
                .HasConversion<string>();

            modelBuilder.Entity<FocusSession>()
                .Property(f => f.Status)
                .HasConversion<string>();
            //
            modelBuilder.Entity<User>()
                .HasMany(u => u.RefreshTokens)
                .WithOne(rt => rt.User)
                .HasForeignKey(rt => rt.UserId)
                .IsRequired();
            modelBuilder.Entity<User>()
                .HasMany(u => u.PlantedFlowers)
                .WithOne(pf => pf.User)
                .HasForeignKey(pf => pf.UserId)
                .IsRequired();
            modelBuilder.Entity<User>()
               .HasMany(u => u.UserGardens)
               .WithOne(ug => ug.User)
               .HasForeignKey(ug => ug.UserId)
               .IsRequired();
            modelBuilder.Entity<User>()
               .HasMany(u => u.FocusSessions)
               .WithOne(fs => fs.User)
               .HasForeignKey(fs => fs.UserId)
               .IsRequired();

            modelBuilder.Entity<User>()
                .HasOne(u => u.UserInventory)
                .WithOne(ui => ui.User)
                .HasForeignKey<UserInventory>(ui => ui.UserId)
                .IsRequired();

            // Quan hệ Garden - Plot (1-N)
            modelBuilder.Entity<UserGarden>()
                .HasMany(g => g.Plots)
                .WithOne(p => p.Garden)
                .HasForeignKey(p => p.GardenId)
                .OnDelete(DeleteBehavior.Cascade); // Khi một vườn bị xóa, tất cả các ô đất trong vườn đó cũng sẽ bị xóa

            // Quan hệ Plot - PlantedFlower (1-1)
            // Một ô đất chứa 1 cây, và 1 cây ứng với 1 ô đất
            modelBuilder.Entity<Plot>()
                .HasOne(p => p.PlantedFlower)
                .WithOne(pf => pf.Plot)
                .HasForeignKey<Plot>(p => p.PlantedFlowerId)
                .IsRequired(false) // PlantedFlowerId có thể null, vì ô đất có thể chưa trồng cây
                .OnDelete(DeleteBehavior.SetNull); // Khi cây bị xóa, ô đất vẫn tồn tại nhưng PlantedFlowerId sẽ được set null

            // Quan hệ Inventory - InventoryItem (1-N)
            modelBuilder.Entity<UserInventory>()
                .HasMany(ui => ui.InventoryItems)
                .WithOne(ii => ii.Inventory)
                .HasForeignKey(ii => ii.InventoryId)
                .OnDelete(DeleteBehavior.Cascade); // Khi một inventory bị xóa, tất cả các item trong inventory đó cũng sẽ bị xóa

            //InventoryItem(optional)
            modelBuilder.Entity<InventoryItem>()
                .HasOne(ii => ii.FlowerTemplate)
                .WithMany(ft => ft.InventoryItems)
                .HasForeignKey(ii => ii.FlowerTemplateId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull); // Khi một FlowerTemplate bị xóa, các InventoryItem liên quan sẽ không bị xóa nhưng sẽ có FlowerTemplateId được set null

            modelBuilder.Entity<InventoryItem>()
                .HasOne(ii => ii.Item)
                .WithMany(i => i.InventoryItems)
                .HasForeignKey(ii => ii.ItemId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull); // Khi một Item bị xóa, các InventoryItem liên quan sẽ không bị xóa nhưng sẽ có ItemId được set null

            modelBuilder.Entity<InventoryItem>()
                .HasOne(ii => ii.Decor)
                .WithMany(d => d.InventoryItems)
                .HasForeignKey(ii => ii.DecorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull); // Khi một Decor bị xóa, các InventoryItem liên quan sẽ không bị xóa nhưng sẽ có DecorId được set null

            modelBuilder.Entity<FlowerTemplate>()
                .HasOne(ft => ft.Synergy)
                .WithMany(s => s.FlowerTemplates)
                .HasForeignKey(ft => ft.SynergyId)
                .IsRequired(false) // SynergyId có thể null, vì một FlowerTemplate có thể không thuộc về bất kỳ Synergy nào
                .OnDelete(DeleteBehavior.SetNull); // Khi một Synergy bị xóa, các FlowerTemplate liên quan sẽ không bị xóa nhưng sẽ có SynergyId được set null
        
            ////image and decor
            //modelBuilder.Entity<Decor>()
            //    .HasOne(d => d.Image)
            //    .WithOne(i => i.Decor)
            //    .HasForeignKey<Image>(i => i.DecorId)
            //    .IsRequired(false) // Image có thể không có DecorId, vì một Image có thể không thuộc về bất kỳ Decor nào
            //    .OnDelete(DeleteBehavior.SetNull); // Khi một Decor bị xóa, Image liên quan sẽ không bị xóa nhưng sẽ có DecorId được set null
// Unique index: one garden per user (prevents duplicate-creation race condition)
            modelBuilder.Entity<UserGarden>()
                .HasIndex(g => g.UserId)
                .IsUnique();

            // Unique partial index: one InventoryItem row per (inventory, item) pair
            modelBuilder.Entity<InventoryItem>()
                .HasIndex(ii => new { ii.InventoryId, ii.ItemId })
                .IsUnique()
                .HasFilter("\"ItemId\" IS NOT NULL");

            // Global query filter: soft-deleted PlantedFlowers never appear in queries
            modelBuilder.Entity<PlantedFlower>()
                .HasQueryFilter(pf => !pf.IsDeleted);

            modelBuilder.Entity<UserDecoPlacement>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<UserDecoPlacement>()
                .HasOne(p => p.InventoryItem)
                .WithMany()
                .HasForeignKey(p => p.InventoryItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserDecoPlacement>()
                .Property(p => p.PositionX)
                .HasColumnType("REAL");

            modelBuilder.Entity<UserDecoPlacement>()
                .Property(p => p.PositionY)
                .HasColumnType("REAL");

            modelBuilder.Entity<UserDecoPlacement>()
                .HasIndex(p => new { p.InventoryItemId, p.SceneName });

            // DailyTaskDefinition — enum-to-string storage
            modelBuilder.Entity<DailyTaskDefinition>()
                .Property(t => t.Type)
                .HasConversion<string>();
            modelBuilder.Entity<DailyTaskDefinition>()
                .Property(t => t.Cycle)
                .HasConversion<string>();

            // UserTaskProgress — FK to DailyTaskDefinition and User (no nav on User)
            modelBuilder.Entity<UserTaskProgress>()
                .HasOne(p => p.TaskDefinition)
                .WithMany(t => t.UserProgresses)
                .HasForeignKey(p => p.TaskDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserTaskProgress>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserTaskProgress>()
                .HasIndex(p => new { p.UserId, p.TaskDefinitionId })
                .IsUnique();

            // PaymentOrder — enum-to-string storage, unique OrderCode, FK-only relations (no nav collections)
            modelBuilder.Entity<PaymentOrder>()
                .Property(o => o.Status)
                .HasConversion<string>();
            modelBuilder.Entity<PaymentOrder>()
                .HasIndex(o => o.OrderCode)
                .IsUnique();
            modelBuilder.Entity<PaymentOrder>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PaymentOrder>()
                .HasOne(o => o.CoinPackage)
                .WithMany()
                .HasForeignKey(o => o.CoinPackageId)
                .OnDelete(DeleteBehavior.Restrict);

            // GiftCode — unique Code, 1-to-many GiftCodeReward with cascade delete
            modelBuilder.Entity<GiftCode>()
                .HasIndex(g => g.Code)
                .IsUnique();
            modelBuilder.Entity<GiftCode>()
                .HasMany(g => g.Rewards)
                .WithOne(r => r.GiftCode)
                .HasForeignKey(r => r.GiftCodeId)
                .OnDelete(DeleteBehavior.Cascade);

            // GiftCodeReward — enum-to-string storage; Id is client-generated (Guid.NewGuid() in C#), not
            // DB-generated — without ValueGeneratedNever(), EF's change tracker assumes any entity with a
            // non-default key value already exists in the DB and marks new rewards added via collection
            // navigation as Modified instead of Added, causing a DbUpdateConcurrencyException on save.
            modelBuilder.Entity<GiftCodeReward>()
                .Property(r => r.Id)
                .ValueGeneratedNever();
            modelBuilder.Entity<GiftCodeReward>()
                .Property(r => r.RewardType)
                .HasConversion<string>();

            // UserGiftCodeRedemption — FK-only relations (no nav on User or GiftCode), unique (UserId, GiftCodeId)
            modelBuilder.Entity<UserGiftCodeRedemption>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserGiftCodeRedemption>()
                .HasOne<GiftCode>()
                .WithMany()
                .HasForeignKey(r => r.GiftCodeId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserGiftCodeRedemption>()
                .HasIndex(r => new { r.UserId, r.GiftCodeId })
                .IsUnique();

            modelBuilder.Entity<CharacterConfig>()
                .HasIndex(cc => cc.CharacterIndex)
                .IsUnique();
            modelBuilder.Entity<CharacterConfig>()
                .HasQueryFilter(cc => !cc.IsDeleted);
            modelBuilder.Entity<CharacterConfig>()
                .UseXminAsConcurrencyToken();
        }
    }
}

