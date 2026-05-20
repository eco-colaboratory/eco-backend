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

        public async Task<(ApiResponse<DecorDto>? Success, ApiError? Error)> UpdateDecorAsync(string id, UpdateDecorRequest request)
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

            if (decor.IsDeleted)
            {
                return (null, ApiError.Create(400, "Cannot update a deleted decor."));
            }

            bool isUpdated = false;

            if (!string.IsNullOrEmpty(request.Name) && request.Name != decor.Name)
            {
                decor.Name = request.Name;
                isUpdated = true;
            }

            if (request.Price.HasValue && request.Price.Value != decor.Price)
            {
                decor.Price = request.Price.Value;
                isUpdated = true;
            }

            if (request.ImageUrl != null && request.ImageUrl != decor.ImageUrl)
            {
                decor.ImageUrl = request.ImageUrl;
                isUpdated = true;
            }

            if (isUpdated)
            {
                await _unitOfWork.BeginTransactionAsync();
                _unitOfWork.Decors.Update(decor);
                var result = await _unitOfWork.CommitAsync();
                if (result <= 0)
                {
                    return (null, ApiError.Create(500, "Failed to update decor."));
                }
            }

            var dto = _mapper.Map<DecorDto>(decor);
            return (ApiResponse<DecorDto>.Create(dto, "Decor updated successfully."), null);
        }

        public async Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteDecorAsync(string id)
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

            if (decor.IsDeleted)
            {
                return (null, ApiError.Create(400, "Decor is already deleted."));
            }
            await _unitOfWork.BeginTransactionAsync();
            decor.IsDeleted = true;
            _unitOfWork.Decors.Update(decor);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                return (ApiResponse<bool>.Create(true, "Decor deleted successfully."), null);
            }

            return (null, ApiError.Create(500, "Failed to delete decor."));
        }
    }
}
