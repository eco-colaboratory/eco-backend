using Application.DTOs.Auth;
using Application.Helpers;


namespace Application.Interfaces
{
    public interface IUserService
    {
        Task<(ApiResponse<LoginResponse>? Success, ApiError? Error)> Login(LoginRequest request);
        Task<(ApiResponse<RegisterResponse>? Success, ApiError? Error)> Register(RegisterRequest request);
        Task<(ApiResponse<RefreshTokenResponse>? Success, ApiError? Error)> RefreshToken(RefreshTokenRequest request);
        Task<(ApiResponse<string>? Success, ApiError? Error)> BanUserAsync(string userId);
    }
}
