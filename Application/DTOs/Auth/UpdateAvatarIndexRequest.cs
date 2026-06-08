using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth
{
    public class UpdateAvatarIndexRequest
    {
        [Range(0, 5, ErrorMessage = "AvatarIndex must be between 0 and 5")]
        public int AvatarIndex { get; set; }
    }
}
