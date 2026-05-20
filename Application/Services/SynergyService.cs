using Application.DTOs.Synergy;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;
using System.Threading.Tasks;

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

        public async Task<(ApiResponse<SynergyDto>? Success, ApiError? Error)> AddSynergyAsync(AddSynergyRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();

            var synergy = _mapper.Map<Synergy>(request);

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
