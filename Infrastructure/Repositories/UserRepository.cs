using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> GetUserByRefreshTokenAsync(string hashedRefreshToken)
        {
            return await _dbSet.Include(u => u.RefreshTokens)
                               .FirstOrDefaultAsync(u => u.RefreshTokens.Any(rt => rt.HashedToken == hashedRefreshToken));
        }

        public async Task<(IEnumerable<User> Users, int TotalCount)> GetPlayersAsync(bool? isBanned, string? sortBy, bool sortDescending, int page, int pageSize)
        {
            var query = _dbSet.Where(u => u.Role == UserRole.Player);

            if (isBanned.HasValue)
            {
                query = query.Where(u => u.IsBanned == isBanned.Value);
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy.ToLower())
                {
                    case "level":
                        query = sortDescending ? query.OrderByDescending(u => u.Level) : query.OrderBy(u => u.Level);
                        break;
                    case "currency":
                        query = sortDescending ? query.OrderByDescending(u => u.Currency) : query.OrderBy(u => u.Currency);
                        break;
                    case "createdat":
                        query = sortDescending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt);
                        break;
                    default:
                        query = query.OrderByDescending(u => u.CreatedAt);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(u => u.CreatedAt);
            }

            var totalCount = await query.CountAsync();

            var users = await query.Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

            return (users, totalCount);
        }
    }
}
