using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class FocusSessionRepository : GenericRepository<FocusSession>, IFocusSessionRepository
    {
        public FocusSessionRepository(AppDbContext context) : base(context) { }
    }
}
