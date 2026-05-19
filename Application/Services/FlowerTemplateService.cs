using Application.DTOs.FlowerTemplate;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class FlowerTemplateService : IFlowerTemplateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FlowerTemplateService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<FlowerTemplateDto>? Success, ApiError? Error)> GetFlowerTemplateByIdAsync(string id)
        {
            //check id is null or empty and is valid guid
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid flowerGuid))
            {
                return (null, ApiError.Create(400, "Invalid flower template ID."));
            }

            var flowerTemplate = await _unitOfWork.FlowerTemplates.GetByIdAsync(flowerGuid);
            if (flowerTemplate == null)
            {
                return (null, ApiError.Create(404, "Flower template not found."));
            }

            var dto = _mapper.Map<FlowerTemplateDto>(flowerTemplate);
            return (ApiResponse<FlowerTemplateDto>.Create(dto, "Flower template retrieved successfully."), null);
        }

        public async Task<(ApiResponse<IEnumerable<FlowerTemplateDto>>? Success, ApiError? Error)> GetAllFlowerTemplatesAsync(FlowerTemplateQueryParameters queryParams)
        {
            var (templates, totalCount) = await _unitOfWork.FlowerTemplates.GetFlowerTemplatesAsync(
                queryParams.SynergyId,
                queryParams.SortBy,
                queryParams.SortDescending,
                queryParams.Page,
                queryParams.PageSize
            );

            var templateDtos = _mapper.Map<IEnumerable<FlowerTemplateDto>>(templates);

            var metaData = new PaginationMeta(totalCount, queryParams.PageSize, queryParams.Page);

            return (ApiResponse<IEnumerable<FlowerTemplateDto>>.Create(templateDtos, "Flower templates retrieved successfully.", metaData), null);
        }

        public async Task<(ApiResponse<FlowerTemplateDto>? Success, ApiError? Error)> AddFlowerTemplateAsync(AddFlowerTemplateRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();

            var flowerTemplate = _mapper.Map<FlowerTemplate>(request);

            await _unitOfWork.FlowerTemplates.AddAsync(flowerTemplate);
            int rs = await _unitOfWork.CommitAsync();

            if(rs > 0)
            {
                var dto = _mapper.Map<FlowerTemplateDto>(flowerTemplate);
                return (ApiResponse<FlowerTemplateDto>.Create(dto, "Flower template added successfully"), null);
            }
           return (null, ApiError.Create(500, "Failed to add flower template"));

        }
    }
}
