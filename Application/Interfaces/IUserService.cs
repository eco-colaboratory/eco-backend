using Application.DTOs.Auth;
using Application.Helpers;


namespace Application.Interfaces
{
    public interface IUserService
    {
        //Task<GenericResult<LoginResponse>> Login(LoginRequest request);
        Task<(ApiResponse<RegisterResponse>? Success, ApiError? Error)> Register(RegisterRequest request);
    }
}
