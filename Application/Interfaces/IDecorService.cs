using Application.DTOs.Decor;
using Application.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IDecorService
    {
        Task<(ApiResponse<DecorDto>? Success, ApiError? Error)> AddDecorAsync(AddDecorRequest request);
        Task<(ApiResponse<IEnumerable<DecorDto>>? Success, ApiError? Error)> GetAllDecorsAsync(DecorQueryParameters queryParams);
        Task<(ApiResponse<DecorDto>? Success, ApiError? Error)> GetDecorByIdAsync(string id);
        Task<(ApiResponse<DecorDto>? Success, ApiError? Error)> UpdateDecorAsync(string id, UpdateDecorRequest request);
        Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteDecorAsync(string id);
    }
}
