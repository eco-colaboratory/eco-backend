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
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid flowerGuid))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidFlowerTemplateId));
            }

            var flowerTemplate = await _unitOfWork.FlowerTemplates.GetByIdAsync(flowerGuid);
            if (flowerTemplate == null)
            {
                return (null, ApiError.Create(404, Constant.Error.FlowerTemplateNotFound));
            }

            var dto = _mapper.Map<FlowerTemplateDto>(flowerTemplate);
            return (ApiResponse<FlowerTemplateDto>.Create(dto, Constant.Success.FlowerTemplateRetrieved), null);
        }

        public async Task<(ApiResponse<IEnumerable<FlowerTemplateDto>>? Success, ApiError? Error)> GetAllFlowerTemplatesAsync(FlowerTemplateQueryParameters queryParams)
        {
            var (templates, totalCount) = await _unitOfWork.FlowerTemplates.GetFlowerTemplatesAsync(
                queryParams.IsDeleted,
                queryParams.Search,
                queryParams.SortBy,
                queryParams.SortDescending,
                queryParams.Page,
                queryParams.PageSize
            );

            var templateDtos = _mapper.Map<IEnumerable<FlowerTemplateDto>>(templates);

            var metaData = new PaginationMeta(totalCount, queryParams.PageSize, queryParams.Page);

            return (ApiResponse<IEnumerable<FlowerTemplateDto>>.Create(templateDtos, Constant.Success.FlowerTemplatesRetrieved, metaData), null);
        }

        public async Task<(ApiResponse<FlowerTemplateDto>? Success, ApiError? Error)> AddFlowerTemplateAsync(AddFlowerTemplateRequest request)
        {
            if (request.SynergyId.HasValue)
            {
                var synergy = await _unitOfWork.Synergies.GetByIdAsync(request.SynergyId.Value);
                if (synergy == null)
                {
                    return (null, ApiError.Create(400, Constant.Error.SynergyNotExistWhenCreatingFlowerTemplate));
                }
            }

            await _unitOfWork.BeginTransactionAsync();

            var flowerTemplate = _mapper.Map<FlowerTemplate>(request);

            await _unitOfWork.FlowerTemplates.AddAsync(flowerTemplate);
            int rs = await _unitOfWork.CommitAsync();

            if(rs > 0)
            {
                var dto = _mapper.Map<FlowerTemplateDto>(flowerTemplate);
                return (ApiResponse<FlowerTemplateDto>.Create(dto, Constant.Success.FlowerTemplateAdded), null);
            }
           return (null, ApiError.Create(500, Constant.Error.FailedToAddFlowerTemplate));

        }

        public async Task<(ApiResponse<FlowerTemplateDto>? Success, ApiError? Error)> UpdateFlowerTemplateAsync(string id, UpdateFlowerTemplateRequest request)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid flowerGuid))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidFlowerTemplateId));
            }

            var flowerTemplate = await _unitOfWork.FlowerTemplates.GetByIdAsync(flowerGuid);
            if (flowerTemplate == null)
            {
                return (null, ApiError.Create(404, Constant.Error.FlowerTemplateNotFound));
            }

            if (flowerTemplate.IsDeleted)
            {
                return (null, ApiError.Create(400, Constant.Error.CannotUpdateDeletedFlowerTemplate));
            }

            await _unitOfWork.BeginTransactionAsync();

            if (!string.IsNullOrEmpty(request.Name))
            {
                flowerTemplate.Name = request.Name;
            }

            if (request.BasePrice.HasValue)
            {
                flowerTemplate.BasePrice = request.BasePrice.Value;
            }

            if (!string.IsNullOrEmpty(request.ImageUrl))
            {
                flowerTemplate.ImageUrl = request.ImageUrl;
            }

            if (request.UpdateSynergyIdToNull)
            {
                flowerTemplate.SynergyId = null;
            }
            else if (request.SynergyId.HasValue)
            {
                var synergy = await _unitOfWork.Synergies.GetByIdAsync(request.SynergyId.Value);
                if (synergy == null)
                {
                    return (null, ApiError.Create(400, Constant.Error.SynergyNotExistWhenUpdatingFlowerTemplate));
                }
                flowerTemplate.SynergyId = request.SynergyId.Value;
            }

            _unitOfWork.FlowerTemplates.Update(flowerTemplate);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                var dto = _mapper.Map<FlowerTemplateDto>(flowerTemplate);
                return (ApiResponse<FlowerTemplateDto>.Create(dto, Constant.Success.FlowerTemplateUpdated), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToUpdateFlowerTemplate));
        }

        public async Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteFlowerTemplateAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid flowerGuid))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidFlowerTemplateId));
            }

            var flowerTemplate = await _unitOfWork.FlowerTemplates.GetByIdAsync(flowerGuid);
            if (flowerTemplate == null)
            {
                return (null, ApiError.Create(404, Constant.Error.FlowerTemplateNotFound));
            }

            if(flowerTemplate.IsDeleted)
            {
                return (null, ApiError.Create(400, Constant.Error.FlowerTemplateAlreadyDeleted));
            }

            await _unitOfWork.BeginTransactionAsync();

            flowerTemplate.IsDeleted = true;
            flowerTemplate.DeletedAt = DateTime.UtcNow;

            _unitOfWork.FlowerTemplates.Update(flowerTemplate);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                return (ApiResponse<bool>.Create(true, Constant.Success.FlowerTemplateDeleted), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToDeleteFlowerTemplate));
        }
    }
}
