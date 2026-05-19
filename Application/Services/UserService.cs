using Application.DTOs.Auth;
using Application.DTOs.User;
using Application.Helpers;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<(ApiResponse<LoginResponse>? Success, ApiError? Error)> Login(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Account) || string.IsNullOrWhiteSpace(request.Password))
            {
                return (null, ApiError.Create(400, "Account and Password are required."));
            }

            var user = await _unitOfWork.Users.GetByEmailAsync(request.Account) 
                       ?? await _unitOfWork.Users.GetByUsernameAsync(request.Account);

            if (user == null || !PasswordHasher.VerifyPassword(request.Password, user.HashedPassword))
            {
                return (null, ApiError.Create(401, "Invalid account or password."));
                //401 là lỗi xác thực, có nghĩa là người dùng đã cung cấp thông tin đăng nhập không hợp lệ (email/username hoặc password).
            }

            if (user.IsDeleted)
            {
                return (null, ApiError.Create(403, "Account has been deleted."));
            }

            if (user.IsBanned)
            {
                return (null, ApiError.Create(403, "Account has been banned. Please contact support."));
            }

            var accessToken = JwtHelper.CreateToken(user);

            var refreshTokenString = RefreshTokenHelper.GenerateRefreshToken();
            double refreshTokenExpiresAt = double.Parse(RefreshTokenHelper.JwtExpireDays);
            var refreshToken = new RefreshToken(
                hashedToken: RefreshTokenHelper.HashRefreshToken(refreshTokenString),
                expiresAt: DateTime.UtcNow.AddDays(refreshTokenExpiresAt),
                user: user
            );
            await _unitOfWork.BeginTransactionAsync();
            user.RefreshTokens.Add(refreshToken);
            _unitOfWork.Users.Update(user);
            int rs = await _unitOfWork.CommitAsync();

            if(rs > 0)
            {
                var loginResponse = new LoginResponse()
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshTokenString
                };
                return (ApiResponse<LoginResponse>.Create(loginResponse, "Login successful."), null);
            }
            return (null, ApiError.Create(500, "Login failed by server. Please try again."));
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

            var hashedPassword = PasswordHasher.HashPassword(request.Password);

            var newUser = new User(
                email: request.Email ?? string.Empty,
                username: request.Username ?? string.Empty,
                hashedPassword: hashedPassword,
                firstName: request.FirstName ?? string.Empty,
                lastName: request.LastName ?? string.Empty
            );

            var accessToken = JwtHelper.CreateToken(newUser);
            var refreshTokenString = RefreshTokenHelper.GenerateRefreshToken();
            //get expires at from RefreshTokenHelper
            double refreshTokenExpiresAt = double.Parse(RefreshTokenHelper.JwtExpireDays);

            var refreshToken = new RefreshToken(
                hashedToken: RefreshTokenHelper.HashRefreshToken(refreshTokenString),
                expiresAt: DateTime.UtcNow.AddDays(refreshTokenExpiresAt),
                user: newUser
            );

            newUser.RefreshTokens.Add(refreshToken);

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

        public async Task<(ApiResponse<RefreshTokenResponse>? Success, ApiError? Error)> RefreshToken(RefreshTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return (null, ApiError.Create(400, "Refresh Token is required."));
            }

            var hashedToken = RefreshTokenHelper.HashRefreshToken(request.RefreshToken);

            var user = await _unitOfWork.Users.GetUserByRefreshTokenAsync(hashedToken);

            if (user == null)
            {
                return (null, ApiError.Create(401, "Invalid refresh token."));
            }

            var tokenEntity = user.RefreshTokens.FirstOrDefault(rt => rt.HashedToken == hashedToken);

            if (tokenEntity == null || tokenEntity.ExpiresAt < DateTime.UtcNow)
            {
                return (null, ApiError.Create(401, "Invalid or expired refresh token."));
            }
            await _unitOfWork.BeginTransactionAsync();
            user.RefreshTokens.Remove(tokenEntity);
            var newAccessToken = JwtHelper.CreateToken(user);
            var newRefreshTokenString = RefreshTokenHelper.GenerateRefreshToken();
            double refreshTokenExpiresAt = double.Parse(RefreshTokenHelper.JwtExpireDays);

            var newRefreshToken = new RefreshToken(
                hashedToken: RefreshTokenHelper.HashRefreshToken(newRefreshTokenString),
                expiresAt: DateTime.UtcNow.AddDays(refreshTokenExpiresAt),
                user: user
            );

            
            user.RefreshTokens.Add(newRefreshToken);
            _unitOfWork.Users.Update(user);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                var refreshTokenResponse = new RefreshTokenResponse()
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshTokenString
                };
                return (ApiResponse<RefreshTokenResponse>.Create(refreshTokenResponse, "Token refreshed successfully."), null);
            }
            return (null, ApiError.Create(500, "Failed to refresh token. Please try again."));
        }

        public async Task<(ApiResponse<string>? Success, ApiError? Error)> BanUserAsync(string userId)
        {
            //check if userId is empty, null or userId is not a valid guid
            if (string.IsNullOrWhiteSpace(userId) || !Guid.TryParse(userId, out Guid userGuid))
            {
                return (null, ApiError.Create(400, "Invalid user ID."));
            }


            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
            {
                return (null, ApiError.Create(404, "User not found."));
            }

            if (user.Role != UserRole.Player)
            {
                return (null, ApiError.Create(403, "Only users with Player role can be banned."));
            }

            if (user.IsBanned)
            {
                return (null, ApiError.Create(400, "User is already banned."));
            }

            await _unitOfWork.BeginTransactionAsync();

            user.IsBanned = true;
            _unitOfWork.Users.Update(user);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                return (ApiResponse<string>.Create("Banned successfully", "User has been banned successfully."), null);
            }

            return (null, ApiError.Create(500, "Failed to ban user. Please try again."));
        }

        public async Task<(ApiResponse<IEnumerable<UserDto>>? Success, ApiError? Error)> GetAllPlayersAsync(UserQueryParameters queryParams)
        {
            var (users, totalCount) = await _unitOfWork.Users.GetPlayersAsync(
                queryParams.IsBanned,
                queryParams.SortBy,
                queryParams.SortDescending,
                queryParams.Page,
                queryParams.PageSize
            );

            var userDtos = users.Select(u => new UserDto
            {
                Id = u.Id,
                Email = u.Email,
                Username = u.Username,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Role = u.Role.ToString(),
                Currency = u.Currency,
                Level = u.Level,
                IsBanned = u.IsBanned
            });

            var metaData = new PaginationMeta(totalCount, queryParams.PageSize, queryParams.Page);

            return (ApiResponse<IEnumerable<UserDto>>.Create(userDtos, "Players retrieved successfully.", metaData), null);
        }

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> GetUserByIdAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId) || !Guid.TryParse(userId, out Guid userGuid))
            {
                return (null, ApiError.Create(400, "Invalid user ID."));
            }

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
            {
                return (null, ApiError.Create(404, "User not found."));
            }

            //map user to userDto
            var userDto = mapper.Map<UserDto>(user);

            return (ApiResponse<UserDto>.Create(userDto, "User retrieved successfully."), null);
        }
    }
}
