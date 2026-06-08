using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Auth
{
    public class UpdateAvatarIndexRequest
    {
        [Range(0, 6, ErrorMessage = "AvatarIndex must be between 0 and 6")]
        public int AvatarIndex { get; set; }
    }
}
