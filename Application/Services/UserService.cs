using Application.DTOs.Auth;
using Application.Helpers;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<(ApiResponse<RegisterResponse>? Success, ApiError? Error)> Register(RegisterRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var existingEmail = await _unitOfWork.Users.GetByEmailAsync(request.Email);
                if (existingEmail != null)
                {
                    return (null, ApiError.Create(400, "Email already in use."));
                }
            }

            if (!string.IsNullOrWhiteSpace(request.Username))
            {
                var existingUsername = await _unitOfWork.Users.GetByUsernameAsync(request.Username);
                if (existingUsername != null)
                {
                    return (null, ApiError.Create(400, "Username already in use."));
                    //400 là lỗi client, có nghĩa là yêu cầu không hợp lệ do dữ liệu đầu vào không đúng hoặc thiếu thông tin cần thiết.
                    //Trong trường hợp này, nếu email hoặc username đã tồn tại, server sẽ trả về lỗi 400 để thông báo rằng
                    //yêu cầu đăng ký không thể hoàn thành vì thông tin đã được sử dụng trước đó.
                }
            }

            await _unitOfWork.BeginTransactionAsync();

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password); // Assuming PasswordHasher logic or BCrypt directly

            var newUser = new User(
                email: request.Email ?? string.Empty,
                username: request.Username ?? string.Empty,
                hashedPassword: hashedPassword,
                firstName: request.FirstName ?? string.Empty,
                lastName: request.LastName ?? string.Empty
            );

            var accessToken = JwtHelper.CreateToken(newUser);
            var refreshTokenString = RefreshTokenHelper.GenerateRefreshToken();
            var refreshToken = new RefreshToken(
                hashedToken: RefreshTokenHelper.HashRefreshToken(refreshTokenString),
                expiresAt: DateTime.UtcNow.AddDays(7),
                user: newUser
            );

            await _unitOfWork.Users.AddAsync(newUser);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                var registerResponse = new RegisterResponse()
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshTokenString
                };

                return (ApiResponse<RegisterResponse>.Create(registerResponse, "Registration successful."), null);
            }

            return (null, ApiError.Create(500, "Registration failed. Please try again."));
            //500 là lỗi server, có thể do lỗi database hoặc lỗi không xác định nào đó xảy ra trong quá trình đăng ký.
            //Nó cho biết rằng yêu cầu đã được gửi đến server nhưng server không thể hoàn thành yêu cầu do một lỗi nội bộ.
        }
    }
}
