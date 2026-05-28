using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetUserByRefreshTokenAsync(string hashedRefreshToken);
        Task<(IEnumerable<User> Users, int TotalCount)> GetPlayersAsync(bool? isBanned, string? search, string? sortBy, bool sortDescending, int page, int pageSize);
    }
}
