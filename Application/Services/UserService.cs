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
                return (null, ApiError.Create(400, Constant.Error.AccountAndPasswordRequired));
            }

            var user = await _unitOfWork.Users.GetByEmailAsync(request.Account) 
                       ?? await _unitOfWork.Users.GetByUsernameAsync(request.Account);

            if (user == null || !PasswordHasher.VerifyPassword(request.Password, user.HashedPassword))
            {
                return (null, ApiError.Create(401, Constant.Error.InvalidAccountOrPassword));
                //401 là lỗi xác thực, có nghĩa là người dùng đã cung cấp thông tin đăng nhập không hợp lệ (email/username hoặc password).
            }

            if (user.IsDeleted)
            {
                return (null, ApiError.Create(403, Constant.Error.AccountDeleted));
            }

            if (user.IsBanned)
            {
                return (null, ApiError.Create(403, Constant.Error.AccountBanned));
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
                return (ApiResponse<LoginResponse>.Create(loginResponse, Constant.Success.LoginSuccessful), null);
            }
            return (null, ApiError.Create(500, Constant.Error.LoginFailed));
        }

        public async Task<(ApiResponse<RegisterResponse>? Success, ApiError? Error)> Register(RegisterRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var existingEmail = await _unitOfWork.Users.GetByEmailAsync(request.Email);
                if (existingEmail != null)
                {
                    return (null, ApiError.Create(400, Constant.Error.EmailAlreadyInUse));
                }
            }

            if (!string.IsNullOrWhiteSpace(request.Username))
            {
                var existingUsername = await _unitOfWork.Users.GetByUsernameAsync(request.Username);
                if (existingUsername != null)
                {
                    return (null, ApiError.Create(400, Constant.Error.UsernameAlreadyInUse));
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

                return (ApiResponse<RegisterResponse>.Create(registerResponse, Constant.Success.RegistrationSuccessful), null);
            }

            return (null, ApiError.Create(500, Constant.Error.RegistrationFailed));
            //500 là lỗi server, có thể do lỗi database hoặc lỗi không xác định nào đó xảy ra trong quá trình đăng ký.
            //Nó cho biết rằng yêu cầu đã được gửi đến server nhưng server không thể hoàn thành yêu cầu do một lỗi nội bộ.
        }

        public async Task<(ApiResponse<RefreshTokenResponse>? Success, ApiError? Error)> RefreshToken(RefreshTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return (null, ApiError.Create(400, Constant.Error.RefreshTokenRequired));
            }

            var hashedToken = RefreshTokenHelper.HashRefreshToken(request.RefreshToken);

            var user = await _unitOfWork.Users.GetUserByRefreshTokenAsync(hashedToken);

            if (user == null)
            {
                return (null, ApiError.Create(401, Constant.Error.InvalidRefreshToken));
            }

            var tokenEntity = user.RefreshTokens.FirstOrDefault(rt => rt.HashedToken == hashedToken);

            if (tokenEntity == null || tokenEntity.ExpiresAt < DateTime.UtcNow)
            {
                return (null, ApiError.Create(401, Constant.Error.InvalidOrExpiredRefreshToken));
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
                return (ApiResponse<RefreshTokenResponse>.Create(refreshTokenResponse, Constant.Success.TokenRefreshed), null);
            }
            return (null, ApiError.Create(500, Constant.Error.FailedToRefreshToken));
        }

        public async Task<(ApiResponse<string>? Success, ApiError? Error)> BanUserAsync(string userId)
        {
            //check if userId is empty, null or userId is not a valid guid
            if (string.IsNullOrWhiteSpace(userId) || !Guid.TryParse(userId, out Guid userGuid))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));
            }


            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
            {
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));
            }

            if (user.Role != UserRole.Player)
            {
                return (null, ApiError.Create(403, Constant.Error.OnlyPlayerCanBeBanned));
            }

            if (user.IsBanned)
            {
                return (null, ApiError.Create(400, Constant.Error.UserAlreadyBanned));
            }

            await _unitOfWork.BeginTransactionAsync();

            user.IsBanned = true;
            _unitOfWork.Users.Update(user);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                return (ApiResponse<string>.Create(Constant.Success.BannedSuccessfully, Constant.Success.UserBanned), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToBanUser));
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

            return (ApiResponse<IEnumerable<UserDto>>.Create(userDtos, Constant.Success.PlayersRetrieved, metaData), null);
        }

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> GetUserByIdAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId) || !Guid.TryParse(userId, out Guid userGuid))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));
            }

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
            {
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));
            }

            //map user to userDto
            var userDto = mapper.Map<UserDto>(user);

            return (ApiResponse<UserDto>.Create(userDto, Constant.Success.UserRetrieved), null);
        }
    }
}
