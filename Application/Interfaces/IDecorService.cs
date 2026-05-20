using Application.DTOs.Decor;
using Application.Helpers;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IDecorService
    {
        Task<(ApiResponse<DecorDto>? Success, ApiError? Error)> AddDecorAsync(AddDecorRequest request);
    }
}
