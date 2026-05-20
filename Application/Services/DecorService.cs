using Application.DTOs.Decor;
using Application.DTOs.Decor;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Repositories;
using System.Collections.Generic;

namespace Application.Services
{
    public class DecorService : IDecorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DecorService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(ApiResponse<DecorDto>? Success, ApiError? Error)> GetDecorByIdAsync(string id)
        {
            if (string.IsNullOrEmpty(id) || !Guid.TryParse(id, out Guid decorGuid))
            {
                return (null, ApiError.Create(400, "Invalid decor ID."));
            }

            var decor = await _unitOfWork.Decors.GetByIdAsync(decorGuid);
            if (decor == null)
            {
                return (null, ApiError.Create(404, "Decor not found."));
            }

            var dto = _mapper.Map<DecorDto>(decor);
            return (ApiResponse<DecorDto>.Create(dto, "Decor retrieved successfully."), null);
        }

        public async Task<(ApiResponse<IEnumerable<DecorDto>>? Success, ApiError? Error)> GetAllDecorsAsync(DecorQueryParameters queryParams)
        {
            var (decors, totalCount) = await _unitOfWork.Decors.GetDecorsAsync(
                queryParams.IsDeleted,
                queryParams.SortBy,
                queryParams.SortDescending,
                queryParams.Page,
                queryParams.PageSize
            );

            var decorDtos = _mapper.Map<IEnumerable<DecorDto>>(decors);

            var metaData = new PaginationMeta(totalCount, queryParams.PageSize, queryParams.Page);

            return (ApiResponse<IEnumerable<DecorDto>>.Create(decorDtos, "Decors retrieved successfully.", metaData), null);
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
