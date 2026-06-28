using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Application.Tests.TestSupport
{
    // Real UnitOfWork/repositories backed by an in-memory SQLite connection — needed (not EF Core's
    // InMemory provider) because PaymentOrderRepository relies on ExecuteUpdateAsync, which only
    // relational providers support.
    public sealed class SqliteUnitOfWorkFactory : IDisposable
    {
        private readonly SqliteConnection _connection;
        public AppDbContext Context { get; }
        public UnitOfWork UnitOfWork { get; }

        public SqliteUnitOfWorkFactory()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new AppDbContext(options);
            Context.Database.EnsureCreated();

            UnitOfWork = new UnitOfWork(
                Context,
                new UserRepository(Context),
                new FlowerTemplateRepository(Context),
                new SynergyRepository(Context),
                new DecorRepository(Context),
                new ItemRepository(Context),
                new ApiConfigRepository(Context),
                new UserGardenRepository(Context),
                new InventoryRepository(Context),
                new FocusSessionRepository(Context),
                new DecoPlacementRepository(Context),
                new RewardTierConfigRepository(Context),
                new CoinPackageRepository(Context),
                new PaymentOrderRepository(Context),
                new GameTipRepository(Context),
                new GiftCodeRepository(Context),
                new UserGiftCodeRedemptionRepository(Context),
                new CharacterConfigRepository(Context));
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}
