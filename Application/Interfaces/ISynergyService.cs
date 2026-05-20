using Application.DTOs.Synergy;
using Application.Helpers;


namespace Application.Interfaces
{
    public interface ISynergyService
    {
        Task<(ApiResponse<IEnumerable<SynergyDto>>? Success, ApiError? Error)> GetSynergiesAsync(SynergyQueryParameters queryParams);
        Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> GetSynergyByIdAsync(string id);
        Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> AddSynergyAsync(AddSynergyRequest request);
        Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> UpdateSynergyAsync(string id, UpdateSynergyRequest request);
        Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteSynergyAsync(string id);
    }
}
