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

        public async Task<(IEnumerable<User> Users, int TotalCount)> GetPlayersAsync(bool? isBanned, string? search, string? sortBy, bool sortDescending, int page, int pageSize)
        {
            var query = _dbSet.Where(u => u.Role == UserRole.Player);

            if (isBanned.HasValue)
            {
                query = query.Where(u => u.IsBanned == isBanned.Value);
            }

            query = SearchQueryHelper.ApplyPlayerSearch(query, search);
            query = ApplySort(query, sortBy, sortDescending);

            var totalCount = await query.CountAsync();

            var users = await query.Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

            return (users, totalCount);
        }

        private static IQueryable<User> ApplySort(IQueryable<User> query, string? sortBy, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                return QuerySortHelper.DefaultCreatedAtDescending(query);
            }

            return sortBy.ToLower() switch
            {
                "level" => sortDescending ? query.OrderByDescending(u => u.Level) : query.OrderBy(u => u.Level),
                "currency" => sortDescending ? query.OrderByDescending(u => u.Currency) : query.OrderBy(u => u.Currency),
                "createdat" => sortDescending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
                _ => QuerySortHelper.DefaultCreatedAtDescending(query),
            };
        }
    }
}
