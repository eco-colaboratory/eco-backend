using Application.DTOs.Decor;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Application.Services
{
    public class DecorService : IDecorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<DecorService> _logger;

        public DecorService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<DecorService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<(ApiResponse<DecorDto>? Success, ApiError? Error)> AddDecorAsync(AddDecorRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();

            var decor = _mapper.Map<Decor>(request);

            await _unitOfWork.Decors.AddAsync(decor);
            var result = await _unitOfWork.CommitAsync();
            
            if(result > 0)
            {
                var decorDto = _mapper.Map<DecorDto>(decor);
                return (ApiResponse<DecorDto>.Create(decorDto, "Decor added successfully"), null);
            }
            return (null, ApiError.Create(null, "Failed to add decor"));

        }
    }
}
