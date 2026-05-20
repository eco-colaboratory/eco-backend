namespace Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        public IUserRepository Users { get; }
        public IFlowerTemplateRepository FlowerTemplates { get; }
        public ISynergyRepository Synergies { get; }
        Task BeginTransactionAsync();
        Task<int> CommitAsync();
    }
}
