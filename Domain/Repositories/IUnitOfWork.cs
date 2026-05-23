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
        Task BeginTransactionAsync();
        Task<int> CommitAsync();
    }
}
