using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth
{
    public class UpdateCharacterIndexRequest
    {
        [Range(0, 99, ErrorMessage = "CharacterIndex must be between 0 and 99")]
        public int CharacterIndex { get; set; }
    }
}
