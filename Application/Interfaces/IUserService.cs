using Application.DTOs.Auth;
using Application.DTOs.User;
using Application.Helpers;


namespace Application.Interfaces
{
    public interface IUserService
    {
        Task<(ApiResponse<LoginResponse>? Success, ApiError? Error)> Login(LoginRequest request);
        Task<(ApiResponse<RegisterResponse>? Success, ApiError? Error)> Register(RegisterRequest request);
        Task<(ApiResponse<RefreshTokenResponse>? Success, ApiError? Error)> RefreshToken(RefreshTokenRequest request);
        Task<(ApiResponse<string>? Success, ApiError? Error)> BanUserAsync(string userId);
        Task<(ApiResponse<string>? Success, ApiError? Error)> UnbanUserAsync(string userId);
        Task<(ApiResponse<IEnumerable<UserDto>>? Success, ApiError? Error)> GetAllPlayersAsync(UserQueryParameters queryParams);
        Task<(ApiResponse<UserDto>? Success, ApiError? Error)> GetUserByIdAsync(string userId);
        Task<(ApiResponse<UserDto>? Success, ApiError? Error)> AdminCreateUserAsync(AdminCreateUserRequest request);
        Task<(ApiResponse<UserDto>? Success, ApiError? Error)> AdminUpdateUserAsync(string userId, AdminUpdateUserRequest request);
        Task<(ApiResponse<UserDto>? Success, ApiError? Error)> GetProfileAsync(string userId);
        Task<(ApiResponse<UserDto>? Success, ApiError? Error)> UpdateProfileAsync(string userId, UpdateProfileRequest request);
        Task<(ApiResponse<string>? Success, ApiError? Error)> ChangePasswordAsync(string userId, ChangePasswordRequest request);
        Task<(ApiResponse<UserDto>? Success, ApiError? Error)> AdminTopUpCoinAsync(AdminTopUpCoinRequest request);
        Task<(ApiResponse<UserDto>? Success, ApiError? Error)> UpdateAvatarIndexAsync(string userId, UpdateAvatarIndexRequest request);
        Task<(ApiResponse<UserDto>? Success, ApiError? Error)> SelectInitialCharacterAsync(string userId, UpdateCharacterIndexRequest request);
        Task<(ApiResponse<UserDto>? Success, ApiError? Error)> UpdateCharacterIndexAsync(string userId, UpdateCharacterIndexRequest request);
        Task<(ApiResponse<string>? Success, ApiError? Error)> DeleteUserPermanentlyAsync(string userId);
    }
}
