using Domain.Abstraction;

namespace Domain.Entities
{
    public class CharacterConfig : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int CharacterIndex { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Price { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
