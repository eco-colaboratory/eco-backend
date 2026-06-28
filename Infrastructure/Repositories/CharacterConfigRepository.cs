using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CharacterConfigRepository : GenericRepository<CharacterConfig>, ICharacterConfigRepository
    {
        public CharacterConfigRepository(AppDbContext context) : base(context) { }

        public async Task<CharacterConfig?> GetByCharacterIndexAsync(int charIdx)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.CharacterIndex == charIdx);
        }
    }
}
