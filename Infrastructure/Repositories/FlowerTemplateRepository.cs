using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class FlowerTemplateRepository : GenericRepository<FlowerTemplate>, IFlowerTemplateRepository
    {
        public FlowerTemplateRepository(AppDbContext context) : base(context)
        {
        }
    }
}
