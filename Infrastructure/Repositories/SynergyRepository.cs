using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class SynergyRepository : GenericRepository<Synergy>, ISynergyRepository
    {
        public SynergyRepository(AppDbContext context) : base(context)
        {
        }
    }
}
