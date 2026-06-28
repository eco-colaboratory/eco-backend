using Domain.Entities;

namespace Domain.Repositories
{
    public interface ICharacterConfigRepository : IGenericRepository<CharacterConfig>
    {
        Task<CharacterConfig?> GetByCharacterIndexAsync(int charIdx);
    }
}
