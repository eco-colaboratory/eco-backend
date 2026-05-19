using Application.DTOs.FlowerTemplate;
using Application.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IFlowerTemplateService
    {
        Task<(ApiResponse<FlowerTemplateDto>? Success, ApiError? Error)> GetFlowerTemplateByIdAsync(string id);
        Task<(ApiResponse<IEnumerable<FlowerTemplateDto>>? Success, ApiError? Error)> GetAllFlowerTemplatesAsync(FlowerTemplateQueryParameters queryParams);
        Task<(ApiResponse<FlowerTemplateDto>? Success, ApiError? Error)> AddFlowerTemplateAsync(AddFlowerTemplateRequest request);
    }
}
