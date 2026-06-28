namespace Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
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
        Task BeginTransactionAsync();
        Task RollbackAsync();
        Task<int> CommitAsync();
        /// <summary>Returns (rows, hasConcurrencyConflict). Use when [ConcurrencyCheck] fields are involved.</summary>
        Task<(int Rows, bool HasConcurrencyConflict)> TryCommitAsync();
    }
}
