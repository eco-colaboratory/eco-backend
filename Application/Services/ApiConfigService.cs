using Application.DTOs.ApiConfig;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class ApiConfigService : IApiConfigService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ApiConfigService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<ApiConfigDto>? Success, ApiError? Error)> AddApiConfigAsync(AddApiConfigRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();

            var config = _mapper.Map<ApiConfig>(request);
            config.Id = Guid.NewGuid();

            await _unitOfWork.ApiConfigs.AddAsync(config);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                var dto = _mapper.Map<ApiConfigDto>(config);
                return (ApiResponse<ApiConfigDto>.Create(dto, Constant.Success.ApiConfigAdded), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToAddApiConfig));
        }
    }
}
