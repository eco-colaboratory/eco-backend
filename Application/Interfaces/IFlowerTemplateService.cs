using Application.DTOs.FlowerTemplate;
using Application.Helpers;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IFlowerTemplateService
    {
        Task<(ApiResponse<FlowerTemplateDto>? Success, ApiError? Error)> AddFlowerTemplateAsync(AddFlowerTemplateRequest request);
    }
}
