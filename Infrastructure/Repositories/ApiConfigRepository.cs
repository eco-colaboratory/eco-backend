using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class ApiConfigRepository : GenericRepository<ApiConfig>, IApiConfigRepository
    {
        public ApiConfigRepository(AppDbContext context) : base(context) { }
    }
}
