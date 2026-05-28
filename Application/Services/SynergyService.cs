using Application.DTOs.Synergy;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class SynergyService : ISynergyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SynergyService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<IEnumerable<SynergyDto>>? Success, ApiError? Error)> GetSynergiesAsync(SynergyQueryParameters queryParams)
        {
            var (synergies, totalCount) = await _unitOfWork.Synergies.GetSynergiesAsync(
                queryParams.IsDeleted,
                queryParams.Search,
                queryParams.SortBy,
                queryParams.SortDescending,
                queryParams.Page,
                queryParams.PageSize
            );

            var synergyDtos = _mapper.Map<IEnumerable<SynergyDto>>(synergies);

            var metaData = new PaginationMeta(totalCount, queryParams.PageSize, queryParams.Page);

            return (ApiResponse<IEnumerable<SynergyDto>>.Create(synergyDtos, Constant.Success.SynergiesRetrieved, metaData), null);
        }

        public async Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> GetSynergyByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return (null, ApiError.Create(400, Constant.Error.SynergyIdRequired));
            }

            if (!Guid.TryParse(id, out Guid synergyId))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidSynergyIdFormat));
            }
            var synergy = await _unitOfWork.Synergies.GetSynergyWithTemplatesByIdAsync(synergyId);
            if (synergy == null)
            {
                return (null, ApiError.Create(404, Constant.Error.SynergyNotFound));
            }

            var dto = _mapper.Map<SynergyDto>(synergy);
            return (ApiResponse<SynergyDto>.Create(dto, Constant.Success.SynergyRetrieved), null);
        }

        public async Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> AddSynergyAsync(AddSynergyRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();

            var synergy = _mapper.Map<Synergy>(request);

            if (request.FlowerTemplateIds != null && request.FlowerTemplateIds.Any())
            {
                foreach (var id in request.FlowerTemplateIds)
                {
                    var template = await _unitOfWork.FlowerTemplates.GetByIdAsync(id);
                    if (template == null)
                    {
                        return (null, ApiError.Create(400, string.Format(Constant.Error.FlowerTemplateNotFoundById, id)));
                    }
                    synergy.FlowerTemplates.Add(template);
                }
            }

            await _unitOfWork.Synergies.AddAsync(synergy);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                var dto = _mapper.Map<SynergyDto>(synergy);
                return (ApiResponse<SynergyDto>.Create(dto, Constant.Success.SynergyAdded), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToAddSynergy));
        }

        public async Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> UpdateSynergyAsync(string id, UpdateSynergyRequest request)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return (null, ApiError.Create(400, Constant.Error.SynergyIdRequired));
            }

            if (!Guid.TryParse(id, out Guid synergyId))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidSynergyIdFormat));
            }

            var synergy = await _unitOfWork.Synergies.GetSynergyWithTemplatesByIdAsync(synergyId);
            if (synergy == null)
            {
                return (null, ApiError.Create(404, Constant.Error.SynergyNotFound));
            }

            if (synergy.IsDeleted)
            {
                return (null, ApiError.Create(400, Constant.Error.CannotUpdateDeletedSynergy));
            }

            if (request.Name != null) synergy.Name = request.Name;
            if (request.XpPlus.HasValue) synergy.XpPlus = request.XpPlus.Value;
            if (request.CooldownMinus.HasValue) synergy.CooldownMinus = request.CooldownMinus.Value;

            if (request.FlowerTemplateIds != null && request.FlowerTemplateIds.Any())
            {
                synergy.FlowerTemplates.Clear();
                foreach (var templateId in request.FlowerTemplateIds)
                {
                    var template = await _unitOfWork.FlowerTemplates.GetByIdAsync(templateId);
                    if (template == null)
                    {
                        return (null, ApiError.Create(400, string.Format(Constant.Error.FlowerTemplateNotFoundById, templateId)));
                    }
                    synergy.FlowerTemplates.Add(template);
                }
            }
            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.Synergies.Update(synergy);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                var dto = _mapper.Map<SynergyDto>(synergy);
                return (ApiResponse<SynergyDto>.Create(dto, Constant.Success.SynergyUpdated), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToUpdateSynergy));
        }

        public async Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteSynergyAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return (null, ApiError.Create(400, Constant.Error.SynergyIdRequired));
            }

            if (!Guid.TryParse(id, out Guid synergyId))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidSynergyIdFormat));
            }

            var synergy = await _unitOfWork.Synergies.GetByIdAsync(synergyId);
            if (synergy == null)
            {
                return (null, ApiError.Create(404, Constant.Error.SynergyNotFound));
            }

            if(synergy.IsDeleted)
            {
                return (null, ApiError.Create(400, Constant.Error.SynergyAlreadyDeleted));
            }

            await _unitOfWork.BeginTransactionAsync();
            synergy.IsDeleted = true;
            synergy.DeletedAt = DateTime.UtcNow;
            _unitOfWork.Synergies.Update(synergy);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                return (ApiResponse<bool>.Create(true, Constant.Success.SynergyDeleted), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToDeleteSynergy));
        }
    }
}
