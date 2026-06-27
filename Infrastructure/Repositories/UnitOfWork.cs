using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaction;

        public IUserRepository Users { get; }
        public IFlowerTemplateRepository FlowerTemplates { get; }
        public ISynergyRepository Synergies { get; }
        public IDecorRepository Decors { get; }
        public IItemRepository Items { get; }
        public IApiConfigRepository ApiConfigs { get; }
        public IUserGardenRepository UserGardens { get; }
        public IInventoryRepository Inventories { get; }
        public IFocusSessionRepository FocusSessions { get; }
        public IDecoPlacementRepository DecoPlacemens { get; }
        public IRewardTierConfigRepository RewardTierConfigs { get; }
        public ICoinPackageRepository CoinPackages { get; }
        public IPaymentOrderRepository PaymentOrders { get; }
        public IGameTipRepository GameTips { get; }
        public IGiftCodeRepository GiftCodes { get; }
        public IUserGiftCodeRedemptionRepository UserGiftCodeRedemptions { get; }
        public ICharacterConfigRepository CharacterConfigs { get; }

        public UnitOfWork(
            AppDbContext context,
            IUserRepository users,
            IFlowerTemplateRepository flowerTemplates,
            ISynergyRepository synergies,
            IDecorRepository decors,
            IItemRepository items,
            IApiConfigRepository apiConfigs,
            IUserGardenRepository userGardens,
            IInventoryRepository inventories,
            IFocusSessionRepository focusSessions,
            IDecoPlacementRepository decoPlacemens,
            IRewardTierConfigRepository rewardTierConfigs,
            ICoinPackageRepository coinPackages,
            IPaymentOrderRepository paymentOrders,
            IGameTipRepository gameTips,
            IGiftCodeRepository giftCodes,
            IUserGiftCodeRedemptionRepository userGiftCodeRedemptions,
            ICharacterConfigRepository characterConfigs)
        {
            _context = context;
            Users = users;
            FlowerTemplates = flowerTemplates;
            Synergies = synergies;
            Decors = decors;
            Items = items;
            ApiConfigs = apiConfigs;
            UserGardens = userGardens;
            Inventories = inventories;
            FocusSessions = focusSessions;
            DecoPlacemens = decoPlacemens;
            RewardTierConfigs = rewardTierConfigs;
            CoinPackages = coinPackages;
            PaymentOrders = paymentOrders;
            GameTips = gameTips;
            GiftCodes = giftCodes;
            UserGiftCodeRedemptions = userGiftCodeRedemptions;
            CharacterConfigs = characterConfigs;
        }

        public async Task BeginTransactionAsync()
        {
            if (_transaction is null)
            {
                _transaction = await _context.Database.BeginTransactionAsync();
            }
        }

        public async Task<int> CommitAsync()
        {
            try
            {
                int result = await _context.SaveChangesAsync();
                if (_transaction is not null)
                {
                    await _transaction.CommitAsync();
                }
                return result;
            }
            catch
            {
                await RollbackAsync();
                await DisposeTransactionAsync();
                throw;
            }
            finally
            {
                await DisposeTransactionAsync();
            }
        }

        public async Task<(int Rows, bool HasConcurrencyConflict)> TryCommitAsync()
        {
            try
            {
                int rows = await _context.SaveChangesAsync();
                if (_transaction is not null)
                    await _transaction.CommitAsync();
                return (rows, false);
            }
            catch (DbUpdateConcurrencyException)
            {
                await RollbackAsync();
                return (0, true);
            }
            catch
            {
                await RollbackAsync();
                await DisposeTransactionAsync();
                throw;
            }
            finally
            {
                await DisposeTransactionAsync();
            }
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task RollbackAsync()
        {
            if (_transaction is not null)
            {
                await _transaction.RollbackAsync();
            }
        }

        private async Task DisposeTransactionAsync()
        {
            if (_transaction is not null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }
}
