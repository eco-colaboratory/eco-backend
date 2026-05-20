using Application.DTOs.Synergy;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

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
                queryParams.SortBy,
                queryParams.SortDescending,
                queryParams.Page,
                queryParams.PageSize
            );

            var synergyDtos = _mapper.Map<IEnumerable<SynergyDto>>(synergies);

            var metaData = new PaginationMeta(totalCount, queryParams.PageSize, queryParams.Page);

            return (ApiResponse<IEnumerable<SynergyDto>>.Create(synergyDtos, "Synergies retrieved successfully.", metaData), null);
        }

        public async Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> GetSynergyByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return (null, ApiError.Create(400, "Synergy ID is required."));
            }
            // Validate the ID format
            if (!Guid.TryParse(id, out Guid synergyId))
            {
                return (null, ApiError.Create(400, "Invalid synergy ID format."));
            }
            var synergy = await _unitOfWork.Synergies.GetSynergyWithTemplatesByIdAsync(synergyId);
            if (synergy == null)
            {
                return (null, ApiError.Create(404, "Synergy not found."));
            }

            var dto = _mapper.Map<SynergyDto>(synergy);
            return (ApiResponse<SynergyDto>.Create(dto, "Synergy retrieved successfully"), null);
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
                        return (null, ApiError.Create(400, $"Flower template with ID '{id}' does not exist."));
                    }
                    synergy.FlowerTemplates.Add(template);
                }
            }

            await _unitOfWork.Synergies.AddAsync(synergy);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                var dto = _mapper.Map<SynergyDto>(synergy);
                return (ApiResponse<SynergyDto>.Create(dto, "Synergy added successfully"), null);
            }

            return (null, ApiError.Create(500, "Failed to add synergy. Please try again."));
        }

        public async Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> UpdateSynergyAsync(string id, UpdateSynergyRequest request)
        {


            if (string.IsNullOrWhiteSpace(id))
            {
                return (null, ApiError.Create(400, "Synergy ID is required."));
            }

            if (!Guid.TryParse(id, out Guid synergyId))
            {
                return (null, ApiError.Create(400, "Invalid synergy ID format."));
            }

            var synergy = await _unitOfWork.Synergies.GetSynergyWithTemplatesByIdAsync(synergyId);
            if (synergy == null)
            {
                return (null, ApiError.Create(404, "Synergy not found."));
            }

            if (synergy.IsDeleted)
            {
                return (null, ApiError.Create(400, "Cannot update a deleted synergy."));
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
                        return (null, ApiError.Create(400, $"Flower template with ID '{templateId}' does not exist."));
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
                return (ApiResponse<SynergyDto>.Create(dto, "Synergy updated successfully"), null);
            }

            return (null, ApiError.Create(500, "Failed to update synergy. Please try no changes were made."));
        }

        public async Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteSynergyAsync(string id)
        {
            

            if (string.IsNullOrWhiteSpace(id))
            {
                return (null, ApiError.Create(400, "Synergy ID is required."));
            }

            if (!Guid.TryParse(id, out Guid synergyId))
            {
                return (null, ApiError.Create(400, "Invalid synergy ID format."));
            }

            var synergy = await _unitOfWork.Synergies.GetByIdAsync(synergyId);
            if (synergy == null)
            {
                return (null, ApiError.Create(404, "Synergy not found."));
            }

            if(synergy.IsDeleted)
            {
                return (null, ApiError.Create(400, "Synergy is already deleted."));
            }

            await _unitOfWork.BeginTransactionAsync();
            synergy.IsDeleted = true;
            synergy.DeletedAt = DateTime.UtcNow;
            _unitOfWork.Synergies.Update(synergy);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                return (ApiResponse<bool>.Create(true, "Synergy deleted successfully"), null);
            }

            return (null, ApiError.Create(500, "Failed to delete synergy."));
        }
    }
}
