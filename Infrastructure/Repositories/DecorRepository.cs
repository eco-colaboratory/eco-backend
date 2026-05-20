using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class DecorRepository : GenericRepository<Decor>, IDecorRepository
    {
        public DecorRepository(AppDbContext context) : base(context) { }
    }
}
