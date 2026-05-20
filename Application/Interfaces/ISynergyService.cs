using Application.DTOs.Synergy;
using Application.Helpers;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ISynergyService
    {
        Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> AddSynergyAsync(AddSynergyRequest request);
    }
}
