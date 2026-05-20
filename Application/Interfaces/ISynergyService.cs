using Application.DTOs.Synergy;
using Application.Helpers;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Application.Interfaces
{
    public interface ISynergyService
    {
        Task<(ApiResponse<IEnumerable<SynergyDto>>? Success, ApiError? Error)> GetSynergiesAsync(SynergyQueryParameters queryParams);
        Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> AddSynergyAsync(AddSynergyRequest request);
    }
}
