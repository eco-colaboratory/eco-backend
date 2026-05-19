using Application.DTOs.FlowerTemplate;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;
using System.Threading.Tasks;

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
