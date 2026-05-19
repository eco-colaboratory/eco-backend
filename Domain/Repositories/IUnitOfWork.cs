namespace Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        public IUserRepository Users { get; }
        public IFlowerTemplateRepository FlowerTemplates { get; }
        Task BeginTransactionAsync();
        Task<int> CommitAsync();
    }
}
