using Application.DTOs.Synergy;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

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
    }
}
