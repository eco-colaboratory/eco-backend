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
            var duplicateError = await CheckDuplicateEmailAndUsernameAsync(request.Email, request.Username, excludeUserId: null);
            if (duplicateError != null)
            {
                return (null, duplicateError);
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

            AttachUserInventory(newUser);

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
                // Seed starter inventory — best-effort, never fails registration
                await SeedStarterInventoryAsync(newUser.UserInventory.Id);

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

        public async Task<(ApiResponse<string>? Success, ApiError? Error)> UnbanUserAsync(string userId)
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

            if (user.Role != UserRole.Player)
            {
                return (null, ApiError.Create(403, Constant.Error.OnlyPlayerCanBeUnbanned));
            }

            if (!user.IsBanned)
            {
                return (null, ApiError.Create(400, Constant.Error.UserNotBanned));
            }

            await _unitOfWork.BeginTransactionAsync();

            user.IsBanned = false;
            _unitOfWork.Users.Update(user);
            int rs = await _unitOfWork.CommitAsync();

            if (rs > 0)
            {
                return (ApiResponse<string>.Create(Constant.Success.UnbannedSuccessfully, Constant.Success.UserUnbanned), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToUnbanUser));
        }

        public async Task<(ApiResponse<string>? Success, ApiError? Error)> DeleteUserPermanentlyAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId) || !Guid.TryParse(userId, out Guid userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));

            try
            {
                await _unitOfWork.BeginTransactionAsync();
                _unitOfWork.Users.Delete(user);
                var rows = await _unitOfWork.CommitAsync();
                if (rows <= 0)
                    return (null, ApiError.Create(500, Constant.Error.FailedToDeleteUser));
                return (ApiResponse<string>.Create(userId, Constant.Success.UserDeleted), null);
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackAsync();
                return (null, ApiError.Create(400, Constant.Error.CannotDeleteUserWithRelatedData));
            }
        }

        public async Task<(ApiResponse<IEnumerable<UserDto>>? Success, ApiError? Error)> GetAllPlayersAsync(UserQueryParameters queryParams)
        {
            var (users, totalCount) = await _unitOfWork.Users.GetPlayersAsync(
                queryParams.IsBanned,
                queryParams.Search,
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

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> GetProfileAsync(string userId)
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

            if (user.IsDeleted)
            {
                return (null, ApiError.Create(403, Constant.Error.AccountDeleted));
            }

            if (user.IsBanned)
            {
                return (null, ApiError.Create(403, Constant.Error.AccountBanned));
            }

            var today = DateTime.UtcNow.Date;
            var lastDate = user.LastLoginDate?.Date;
            if (lastDate != today)
            {
                user.LoginStreak = lastDate == today.AddDays(-1) ? user.LoginStreak + 1 : 1;
                user.LastLoginDate = DateTime.UtcNow;
                try
                {
                    await _unitOfWork.BeginTransactionAsync();
                    _unitOfWork.Users.Update(user);
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception)
                {
                    // Concurrent update or transient failure — streak update is non-critical, continue
                }
            }

            var userDto = mapper.Map<UserDto>(user);
            return (ApiResponse<UserDto>.Create(userDto, Constant.Success.ProfileRetrieved), null);
        }

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> UpdateAvatarIndexAsync(string userId, UpdateAvatarIndexRequest request)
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

            user.AvatarIndex = request.AvatarIndex;
            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.Users.Update(user);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                var dto = mapper.Map<UserDto>(user);
                return (ApiResponse<UserDto>.Create(dto, Constant.Success.AvatarIndexUpdated), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToUpdateAvatarIndex));
        }

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> UpdateCharacterIndexAsync(string userId, UpdateCharacterIndexRequest request)
        {
            if (string.IsNullOrWhiteSpace(userId) || !Guid.TryParse(userId, out Guid userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));

            var owned = System.Text.Json.JsonSerializer.Deserialize<List<int>>(
                string.IsNullOrEmpty(user.OwnedCharacterIndices) ? "[]" : user.OwnedCharacterIndices)
                ?? new List<int>();
            if (!owned.Contains(request.CharacterIndex))
                return (null, ApiError.Create(400, Constant.Error.CharacterNotOwned));

            user.CharacterIndex = request.CharacterIndex;
            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.Users.Update(user);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                var dto = mapper.Map<UserDto>(user);
                return (ApiResponse<UserDto>.Create(dto, Constant.Success.CharacterIndexUpdated), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToUpdateCharacterIndex));
        }

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> SelectInitialCharacterAsync(string userId, UpdateCharacterIndexRequest request)
        {
            if (string.IsNullOrWhiteSpace(userId) || !Guid.TryParse(userId, out Guid userGuid))
                return (null, ApiError.Create(400, Constant.Error.InvalidUserId));

            var user = await _unitOfWork.Users.GetByIdAsync(userGuid);
            if (user == null)
                return (null, ApiError.Create(404, Constant.Error.UserNotFound));

            if (user.HasSelectedInitialCharacter)
                return (null, ApiError.Create(400, Constant.Error.InitialCharacterAlreadySelected));

            var config = await _unitOfWork.CharacterConfigs.GetByCharacterIndexAsync(request.CharacterIndex);
            if (config == null || !config.IsActive)
                return (null, ApiError.Create(404, Constant.Error.CharacterConfigNotFound));

            user.CharacterIndex = request.CharacterIndex;
            user.OwnedCharacterIndices = System.Text.Json.JsonSerializer.Serialize(new List<int> { request.CharacterIndex });
            user.HasSelectedInitialCharacter = true;

            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.Users.Update(user);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                var dto = mapper.Map<UserDto>(user);
                return (ApiResponse<UserDto>.Create(dto, Constant.Success.InitialCharacterSelected), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToUpdateCharacterIndex));
        }

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> AdminCreateUserAsync(AdminCreateUserRequest request)
        {
            var duplicateError = await CheckDuplicateEmailAndUsernameAsync(request.Email, request.UserName, excludeUserId: null);
            if (duplicateError != null)
            {
                return (null, duplicateError);
            }

            await _unitOfWork.BeginTransactionAsync();

            var hashedPassword = PasswordHasher.HashPassword(request.Password);
            var user = mapper.Map<User>(request);
            user.HashedPassword = hashedPassword;
            user.Role = UserRole.Player;
            user.Currency = request.Currency ?? 0;
            user.Level = request.Level ?? 1;

            AttachUserInventory(user);

            await _unitOfWork.Users.AddAsync(user);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                var dto = mapper.Map<UserDto>(user);
                return (ApiResponse<UserDto>.Create(dto, Constant.Success.UserCreated), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToCreateUser));
        }

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> AdminUpdateUserAsync(string userId, AdminUpdateUserRequest request)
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

            if (user.Role != UserRole.Player)
            {
                return (null, ApiError.Create(403, Constant.Error.CannotUpdateNonPlayerUser));
            }

            string? emailToCheck = null;
            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
            {
                emailToCheck = request.Email;
            }

            string? usernameToCheck = null;
            if (!string.IsNullOrWhiteSpace(request.UserName) && request.UserName != user.Username)
            {
                usernameToCheck = request.UserName;
            }

            var duplicateError = await CheckDuplicateEmailAndUsernameAsync(emailToCheck, usernameToCheck, excludeUserId: user.Id);
            if (duplicateError != null)
            {
                return (null, duplicateError);
            }

            bool isUpdated = false;

            if (!string.IsNullOrWhiteSpace(request.FirstName) && request.FirstName != user.FirstName)
            {
                user.FirstName = request.FirstName;
                isUpdated = true;
            }

            if (!string.IsNullOrWhiteSpace(request.LastName) && request.LastName != user.LastName)
            {
                user.LastName = request.LastName;
                isUpdated = true;
            }

            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
            {
                user.Email = request.Email;
                isUpdated = true;
            }

            if (!string.IsNullOrWhiteSpace(request.UserName) && request.UserName != user.Username)
            {
                user.Username = request.UserName;
                isUpdated = true;
            }

            if (!string.IsNullOrWhiteSpace(request.Password) && !PasswordHasher.VerifyPassword(request.Password, user.HashedPassword))
            {
                user.HashedPassword = PasswordHasher.HashPassword(request.Password);
                isUpdated = true;
            }

            if (request.Currency.HasValue && request.Currency.Value != user.Currency)
            {
                user.Currency = request.Currency.Value;
                isUpdated = true;
            }

            if (request.Level.HasValue && request.Level.Value != user.Level)
            {
                user.Level = request.Level.Value;
                isUpdated = true;
            }

            if (request.VitalityReadyAt.HasValue)
            {
                user.VitalityReadyAt = request.VitalityReadyAt.Value.ToUniversalTime();
                isUpdated = true;
            }

            if (!isUpdated)
            {
                return (null, ApiError.Create(400, Constant.Error.NoChangesToUpdate));
            }

            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.Users.Update(user);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                var dto = mapper.Map<UserDto>(user);
                return (ApiResponse<UserDto>.Create(dto, Constant.Success.UserUpdated), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToUpdateUser));
        }

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> UpdateProfileAsync(string userId, UpdateProfileRequest request)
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

            if (user.Role != UserRole.Player)
            {
                return (null, ApiError.Create(403, Constant.Error.OnlyPlayerCanUpdateProfile));
            }

            if (user.IsDeleted)
            {
                return (null, ApiError.Create(403, Constant.Error.AccountDeleted));
            }

            if (user.IsBanned)
            {
                return (null, ApiError.Create(403, Constant.Error.AccountBanned));
            }

            string? emailToCheck = null;
            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
            {
                emailToCheck = request.Email;
            }

            string? usernameToCheck = null;
            if (!string.IsNullOrWhiteSpace(request.UserName) && request.UserName != user.Username)
            {
                usernameToCheck = request.UserName;
            }

            var duplicateError = await CheckDuplicateEmailAndUsernameAsync(emailToCheck, usernameToCheck, excludeUserId: user.Id);
            if (duplicateError != null)
            {
                return (null, duplicateError);
            }

            bool isUpdated = false;

            if (!string.IsNullOrWhiteSpace(request.FirstName) && request.FirstName != user.FirstName)
            {
                user.FirstName = request.FirstName;
                isUpdated = true;
            }

            if (!string.IsNullOrWhiteSpace(request.LastName) && request.LastName != user.LastName)
            {
                user.LastName = request.LastName;
                isUpdated = true;
            }

            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
            {
                user.Email = request.Email;
                isUpdated = true;
            }

            if (!string.IsNullOrWhiteSpace(request.UserName) && request.UserName != user.Username)
            {
                user.Username = request.UserName;
                isUpdated = true;
            }

            if (!isUpdated)
            {
                return (null, ApiError.Create(400, Constant.Error.NoChangesToUpdate));
            }

            await _unitOfWork.BeginTransactionAsync();
            _unitOfWork.Users.Update(user);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                var dto = mapper.Map<UserDto>(user);
                return (ApiResponse<UserDto>.Create(dto, Constant.Success.ProfileUpdated), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToUpdateProfile));
        }

        public async Task<(ApiResponse<string>? Success, ApiError? Error)> ChangePasswordAsync(string userId, ChangePasswordRequest request)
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

            if (user.Role != UserRole.Player)
            {
                return (null, ApiError.Create(403, Constant.Error.OnlyPlayerCanUpdateProfile));
            }

            if (user.IsDeleted)
            {
                return (null, ApiError.Create(403, Constant.Error.AccountDeleted));
            }

            if (user.IsBanned)
            {
                return (null, ApiError.Create(403, Constant.Error.AccountBanned));
            }

            if (!PasswordHasher.VerifyPassword(request.CurrentPassword, user.HashedPassword))
            {
                return (null, ApiError.Create(400, Constant.Error.InvalidCurrentPassword));
            }

            await _unitOfWork.BeginTransactionAsync();
            user.HashedPassword = PasswordHasher.HashPassword(request.NewPassword);
            _unitOfWork.Users.Update(user);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                return (ApiResponse<string>.Create(Constant.Success.PasswordChanged, Constant.Success.PasswordChanged), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToChangePassword));
        }

        public async Task<(ApiResponse<UserDto>? Success, ApiError? Error)> AdminTopUpCoinAsync(AdminTopUpCoinRequest request)
        {
            if (request.Amount <= 0)
                return (null, ApiError.Create(400, Constant.Error.InvalidTopUpAmount));

            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (user == null)
                return (null, ApiError.Create(404, Constant.Error.UserEmailNotFound));

            await _unitOfWork.BeginTransactionAsync();
            user.Currency += request.Amount;
            _unitOfWork.Users.Update(user);
            var result = await _unitOfWork.CommitAsync();

            if (result > 0)
            {
                var dto = mapper.Map<UserDto>(user);
                return (ApiResponse<UserDto>.Create(dto, Constant.Success.CoinToppedUp), null);
            }

            return (null, ApiError.Create(500, Constant.Error.FailedToTopUpCoin));
        }

        private async Task<ApiError?> CheckDuplicateEmailAndUsernameAsync(string? email, string? username, Guid? excludeUserId)
        {
            if (!string.IsNullOrWhiteSpace(email))
            {
                var existingEmail = await _unitOfWork.Users.GetByEmailAsync(email);
                if (existingEmail != null && existingEmail.Id != excludeUserId)
                {
                    return ApiError.Create(400, Constant.Error.EmailAlreadyInUse);
                }
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                var existingUsername = await _unitOfWork.Users.GetByUsernameAsync(username);
                if (existingUsername != null && existingUsername.Id != excludeUserId)
                {
                    return ApiError.Create(400, Constant.Error.UsernameAlreadyInUse);
                }
            }

            return null;
        }

        private static void AttachUserInventory(User user)
        {
            user.UserInventory = new UserInventory();
        }

        private async Task SeedStarterInventoryAsync(Guid inventoryId)
        {
            // Starter pack seeding - best-effort, never fails registration
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var itemTypes = new[] {
                    (Domain.Enums.ItemType.WATER, 5),
                    (Domain.Enums.ItemType.FERTILIZER, 3),
                    (Domain.Enums.ItemType.PESTICIDE, 2)
                };

                foreach (var (type, qty) in itemTypes)
                {
                    var (items, _) = await _unitOfWork.Items.GetItemsAsync(type, false, null, null, false, 1, 1);
                    var item = items.FirstOrDefault();
                    if (item == null) continue;

                    var existing = await _unitOfWork.Inventories.GetInventoryItemForCareAsync(inventoryId, type);
                    if (existing != null)
                    {
                        existing.Quantity += qty;
                        _unitOfWork.Inventories.UpdateInventoryItem(existing);
                    }
                    else
                        await _unitOfWork.Inventories.AddInventoryItemAsync(new InventoryItem { InventoryId = inventoryId, ItemId = item.Id, Quantity = qty });
                }

                var (templates, _) = await _unitOfWork.FlowerTemplates.GetFlowerTemplatesAsync(false, null, null, false, 1, 10);
                foreach (var template in templates.Take(2))
                {
                    var existing = await _unitOfWork.Inventories.GetSeedInventoryItemAsync(inventoryId, template.Id);
                    if (existing != null)
                    {
                        existing.Quantity += 2;
                        _unitOfWork.Inventories.UpdateInventoryItem(existing);
                    }
                    else
                        await _unitOfWork.Inventories.AddInventoryItemAsync(new InventoryItem { InventoryId = inventoryId, FlowerTemplateId = template.Id, Quantity = 2 });
                }

                await _unitOfWork.CommitAsync();
            }
            catch (Exception)
            {
                // Starter pack seeding failure must never fail registration
            }
        }
    }
}
