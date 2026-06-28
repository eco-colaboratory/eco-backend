using Application.DTOs.Payment;
using Application.Helpers;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class AdminCoinPackageService : IAdminCoinPackageService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminCoinPackageService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(ApiResponse<List<AdminCoinPackageDto>>? Success, ApiError? Error)> GetAllAsync()
        {
            var packages = await _unitOfWork.CoinPackages.GetAllAsync(false);
            var result = packages
                .Where(p => !p.IsDeleted)
                .Select(p => ToDto(p))
                .ToList();
            return (ApiResponse<List<AdminCoinPackageDto>>.Create(result, Constant.Success.AdminCoinPackagesRetrieved), null);
        }

        public async Task<(ApiResponse<AdminCoinPackageDto>? Success, ApiError? Error)> CreateAsync(int priceVnd, int coinAmount)
        {
            if (priceVnd <= 0)
                return (null, ApiError.Create(400, Constant.Error.CoinPackagePriceInvalid));
            if (coinAmount <= 0)
                return (null, ApiError.Create(400, Constant.Error.CoinPackageCoinAmountInvalid));

            var package = new CoinPackage
            {
                PriceVnd = priceVnd,
                CoinAmount = coinAmount,
                IsActive = true
            };

            await _unitOfWork.BeginTransactionAsync();
            await _unitOfWork.CoinPackages.AddAsync(package);
            var rows = await _unitOfWork.CommitAsync();
            if (rows <= 0)
                return (null, ApiError.Create(500, Constant.Error.FailedToCreateCoinPackage));

            return (ApiResponse<AdminCoinPackageDto>.Create(ToDto(package), Constant.Success.CoinPackageCreated), null);
        }

        public async Task<(ApiResponse<AdminCoinPackageDto>? Success, ApiError? Error)> UpdateAsync(Guid id, int priceVnd, int coinAmount)
        {
            if (priceVnd <= 0)
                return (null, ApiError.Create(400, Constant.Error.CoinPackagePriceInvalid));
            if (coinAmount <= 0)
                return (null, ApiError.Create(400, Constant.Error.CoinPackageCoinAmountInvalid));

            var package = await _unitOfWork.CoinPackages.GetByIdAsync(id);
            if (package == null || package.IsDeleted)
                return (null, ApiError.Create(404, Constant.Error.CoinPackageNotFound));

            package.PriceVnd = priceVnd;
            package.CoinAmount = coinAmount;
            package.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.CoinPackages.Update(package);
            var rows = await _unitOfWork.CommitAsync();
            if (rows <= 0)
                return (null, ApiError.Create(500, Constant.Error.FailedToUpdateCoinPackage));

            return (ApiResponse<AdminCoinPackageDto>.Create(ToDto(package), Constant.Success.CoinPackageUpdated), null);
        }

        public async Task<(ApiResponse<AdminCoinPackageDto>? Success, ApiError? Error)> UpdateStatusAsync(Guid id, bool isActive)
        {
            var package = await _unitOfWork.CoinPackages.GetByIdAsync(id);
            if (package == null || package.IsDeleted)
                return (null, ApiError.Create(404, Constant.Error.CoinPackageNotFound));

            package.IsActive = isActive;
            package.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.CoinPackages.Update(package);
            var rows = await _unitOfWork.CommitAsync();
            if (rows <= 0)
                return (null, ApiError.Create(500, Constant.Error.FailedToUpdateCoinPackage));

            return (ApiResponse<AdminCoinPackageDto>.Create(ToDto(package), Constant.Success.CoinPackageStatusUpdated), null);
        }

        public async Task<(ApiResponse<bool>? Success, ApiError? Error)> DeleteAsync(Guid id)
        {
            var package = await _unitOfWork.CoinPackages.GetByIdAsync(id);
            if (package == null || package.IsDeleted)
                return (null, ApiError.Create(404, Constant.Error.CoinPackageNotFound));

            package.IsDeleted = true;
            package.DeletedAt = DateTime.UtcNow;

            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.CoinPackages.Update(package);
            var rows = await _unitOfWork.CommitAsync();
            if (rows <= 0)
                return (null, ApiError.Create(500, Constant.Error.FailedToDeleteCoinPackage));

            return (ApiResponse<bool>.Create(true, Constant.Success.CoinPackageDeleted), null);
        }

        private static AdminCoinPackageDto ToDto(CoinPackage p)
            => new() { Id = p.Id.ToString(), PriceVnd = p.PriceVnd, CoinAmount = p.CoinAmount, IsActive = p.IsActive };
    }
}
