namespace Application.Helpers
{
    public static class Constant
    {
        public static class Pagination
        {
            public const int MaxPageSize = 100;
        }

        public static class Validation
        {
            public const string NameRequired = "Tên là bắt buộc.";
            public const string BaseUrlRequired = "BaseUrl là bắt buộc.";
            public const string ApiKeyRequired = "ApiKey là bắt buộc.";
            public const string RefreshIntervalGreaterThanZero = "RefreshInterval phải lớn hơn 0.";
            public const string BasePriceGreaterThanOrEqualZero = "Giá cơ bản phải lớn hơn hoặc bằng 0.";
            public const string XpPlusGreaterThanOrEqualZero = "XpPlus phải lớn hơn hoặc bằng 0.";
            public const string CooldownMinusGreaterThanOrEqualZero = "CooldownMinus phải lớn hơn hoặc bằng 0.";
            public const string PriceGreaterThanOrEqualZero = "Giá phải lớn hơn hoặc bằng 0.";
            public const string CooldownTimeGreaterThanOrEqualZero = "CooldownTime phải lớn hơn hoặc bằng 0.";
            public const string ReceivedExpGreaterThanOrEqualZero = "ReceivedExp phải lớn hơn hoặc bằng 0.";
            public const string RewardCurrencyGreaterThanOrEqualZero = "RewardCurrency phải lớn hơn hoặc bằng 0.";
            public const string RewardXPGreaterThanOrEqualZero = "RewardXP phải lớn hơn hoặc bằng 0.";
            public const string TargetGreaterThanZero = "Target phải lớn hơn 0.";
            public const string InvalidItemType = "Loại vật phẩm không hợp lệ.";
            public const string FirstNameRequired = "Họ là bắt buộc.";
            public const string FirstNameMaxLength = "Họ không được vượt quá 50 ký tự.";
            public const string LastNameRequired = "Tên là bắt buộc.";
            public const string LastNameMaxLength = "Tên không được vượt quá 50 ký tự.";
            public const string PasswordRequired = "Mật khẩu là bắt buộc.";
            public const string PasswordMinLength = "Mật khẩu phải có ít nhất 6 ký tự.";
            public const string EmailOrUsernameRequired = "Phải cung cấp Email hoặc Username.";
            public const string ValidEmailRequired = "Email phải hợp lệ.";
            public const string UsernameMinLength = "Username phải có ít nhất 3 ký tự.";
            public const string AccountRequired = "Email hoặc Username là bắt buộc.";
            public const string CurrentPasswordRequired = "Mật khẩu hiện tại là bắt buộc.";
            public const string NewPasswordMustDifferFromCurrent = "Mật khẩu mới phải khác mật khẩu hiện tại.";
            public const string CurrencyGreaterThanOrEqualZero = "Currency phải lớn hơn hoặc bằng 0.";
            public const string LevelGreaterThanOrEqualOne = "Level phải lớn hơn hoặc bằng 1.";
            public const string LatitudeOutOfRange = "lat phải từ -90 đến 90.";
            public const string LongitudeOutOfRange = "lon phải từ -180 đến 180.";
            public const string WeatherLocationRequired = "Phải cung cấp lat/lon hoặc city.";
            public const string WeatherLocationConflict = "Chỉ được dùng lat/lon hoặc city, không dùng cả hai.";
            public const string WeatherLatLonPairRequired = "lat và lon phải được cung cấp cùng nhau.";
            public const string QuantityMustBeAtLeastOne = "Số lượng phải ít nhất là 1.";
            public const string QuantityCannotExceedLimit = "Số lượng không được vượt quá giới hạn.";
            public const string MustSpecifyOneItemType = "Phải chỉ định ItemId hoặc FlowerTemplateId (không được để trống hoặc cung cấp cả hai).";
            public const string FlowerTemplateIdRequired = "ID mẫu hoa là bắt buộc.";
            public const string PackageIdRequired = "PackageId là bắt buộc.";
            public const string CareActionRequired = "Hành động chăm sóc là bắt buộc.";
            public const string InvalidCareActionValue = "Giá trị hành động chăm sóc không hợp lệ.";
            public const string WeatherCityMaxLength = "Tên thành phố không được vượt quá 100 ký tự.";
            public const string WeatherUnitsInvalid = "units phải là metric, imperial hoặc standard.";
            public const string WeatherLangMaxLength = "lang không được vượt quá 10 ký tự.";
        }

        public static class Success
        {
            public const string ApiConfigAdded = "Thêm cấu hình API thành công.";
            public const string ItemAdded = "Thêm vật phẩm thành công.";
            public const string ItemsRetrieved = "Lấy danh sách vật phẩm thành công.";
            public const string ItemRetrieved = "Lấy thông tin vật phẩm thành công.";
            public const string ItemUpdated = "Cập nhật vật phẩm thành công.";
            public const string ItemDeleted = "Xóa vật phẩm thành công.";
            public const string DecorRetrieved = "Lấy thông tin trang trí thành công.";
            public const string DecorsRetrieved = "Lấy danh sách trang trí thành công.";
            public const string DecorAdded = "Thêm trang trí thành công.";
            public const string DecorUpdated = "Cập nhật trang trí thành công.";
            public const string DecorDeleted = "Xóa trang trí thành công.";
            public const string FlowerTemplateRetrieved = "Lấy thông tin mẫu hoa thành công.";
            public const string FlowerTemplatesRetrieved = "Lấy danh sách mẫu hoa thành công.";
            public const string FlowerTemplateAdded = "Thêm mẫu hoa thành công.";
            public const string FlowerTemplateUpdated = "Cập nhật mẫu hoa thành công.";
            public const string FlowerTemplateDeleted = "Xóa mẫu hoa thành công.";
            public const string SynergiesRetrieved = "Lấy danh sách synergy thành công.";
            public const string SynergyRetrieved = "Lấy thông tin synergy thành công.";
            public const string SynergyAdded = "Thêm synergy thành công.";
            public const string SynergyUpdated = "Cập nhật synergy thành công.";
            public const string SynergyDeleted = "Xóa synergy thành công.";
            public const string LoginSuccessful = "Đăng nhập thành công.";
            public const string RegistrationSuccessful = "Đăng ký thành công.";
            public const string TokenRefreshed = "Làm mới token thành công.";
            public const string UserBanned = "Người dùng đã bị cấm thành công.";
            public const string BannedSuccessfully = "Cấm thành công.";
            public const string UserUnbanned = "Người dùng đã được bỏ cấm thành công.";
            public const string UnbannedSuccessfully = "Bỏ cấm thành công.";
            public const string PlayersRetrieved = "Lấy danh sách người chơi thành công.";
            public const string UserRetrieved = "Lấy thông tin người dùng thành công.";
            public const string UserCreated = "Tạo người dùng thành công.";
            public const string UserUpdated = "Cập nhật người dùng thành công.";
            public const string ProfileRetrieved = "Lấy thông tin cá nhân thành công.";
            public const string ProfileUpdated = "Cập nhật thông tin cá nhân thành công.";
            public const string PasswordChanged = "Đổi mật khẩu thành công.";
            public const string WeatherRetrieved = "Lấy thông tin thời tiết thành công.";
            public const string GardenRetrieved = "Lấy thông tin vườn thành công.";
            public const string FlowerPlanted = "Trồng hoa thành công.";
            public const string CareDone = "Chăm sóc cây thành công.";
            public const string CoinToppedUp = "Nạp coin thành công.";
            public const string DecosFetched = "Lấy danh sách trang trí đã đặt thành công.";
            public const string DecoPlaced = "Đặt trang trí thành công.";
            public const string DecoRecalled = "Thu hồi trang trí thành công.";
            public const string DecoBatchMoved = "Cập nhật vị trí trang trí thành công.";
            public const string FlowerHarvested = "Thu hoạch hoa thành công.";
            public const string FlowerDugUp = "Xúc cây thành công.";
            public const string InventoryRetrieved = "Lấy kho đồ thành công.";
            public const string ItemPurchased = "Mua vật phẩm thành công.";
            public const string ItemGranted = "Tặng vật phẩm thành công.";
            public const string ShopCatalogRetrieved = "Lấy danh sách cửa hàng thành công.";
            public const string ItemToggled = "Cập nhật trạng thái vật phẩm thành công.";
            public const string VitalityClaimed = "Nhận thưởng sức sống thành công.";
            public const string VitalityStatusRetrieved = "Lấy trạng thái sức sống thành công.";
            public const string AvatarIndexUpdated = "Cập nhật avatar thành công.";
            public const string InitialCharacterSelected = "Chọn nhân vật ban đầu thành công.";
            public const string CharacterIndexUpdated = "Cập nhật nhân vật thành công.";
            public const string CoinPackagesRetrieved = "Lấy danh sách gói nạp coin thành công.";
            public const string PaymentOrderCreated = "Tạo đơn nạp coin thành công.";
            public const string PaymentStatusRetrieved = "Lấy trạng thái đơn nạp coin thành công.";
            public const string GiftCodeRedeemed = "Đổi quà thành công.";
            public const string GiftCodeCreated = "Tạo gift code thành công.";
            public const string GiftCodeDeleted = "Xóa gift code thành công.";
            public const string GiftCodeToggled = "Cập nhật trạng thái gift code thành công.";
            public const string GiftCodeUpdated = "Cập nhật gift code thành công.";
            public const string GiftCodeFetched = "Lấy thông tin gift code thành công.";
            public const string AdminShopCatalogRetrieved = "Lấy danh sách cửa hàng (admin) thành công.";
            public const string AdminShopPriceUpdated = "Cập nhật giá thành công.";
            public const string AdminCoinPackagesRetrieved = "Lấy danh sách gói nạp coin (admin) thành công.";
            public const string CoinPackageCreated = "Tạo gói nạp coin thành công.";
            public const string CoinPackageUpdated = "Cập nhật gói nạp coin thành công.";
            public const string CoinPackageStatusUpdated = "Cập nhật trạng thái gói nạp coin thành công.";
            public const string CoinPackageDeleted = "Xóa gói nạp coin thành công.";
            public const string UserDeleted = "Xóa người dùng thành công.";
        }

        public static class Error
        {
            public const string FailedToAddApiConfig = "Thêm cấu hình API thất bại.";
            public const string InvalidItemId = "ID vật phẩm không hợp lệ.";
            public const string ItemNotFound = "Không tìm thấy vật phẩm.";
            public const string CannotUpdateDeletedItem = "Không thể cập nhật vật phẩm đã bị xóa.";
            public const string FailedToAddItem = "Thêm vật phẩm thất bại.";
            public const string FailedToUpdateItem = "Cập nhật vật phẩm thất bại.";
            public const string ItemAlreadyDeleted = "Vật phẩm đã bị xóa trước đó.";
            public const string FailedToDeleteItem = "Xóa vật phẩm thất bại.";
            public const string InvalidDecorId = "ID trang trí không hợp lệ.";
            public const string DecorNotFound = "Không tìm thấy trang trí.";
            public const string FailedToAddDecor = "Thêm trang trí thất bại.";
            public const string CannotUpdateDeletedDecor = "Không thể cập nhật trang trí đã bị xóa.";
            public const string FailedToUpdateDecor = "Cập nhật trang trí thất bại.";
            public const string DecorAlreadyDeleted = "Trang trí đã bị xóa trước đó.";
            public const string FailedToDeleteDecor = "Xóa trang trí thất bại.";
            public const string InvalidFlowerTemplateId = "ID mẫu hoa không hợp lệ.";
            public const string FlowerTemplateNotFound = "Không tìm thấy mẫu hoa.";
            public const string SynergyNotExistWhenCreatingFlowerTemplate = "Synergy khi tạo mẫu hoa không tồn tại.";
            public const string FailedToAddFlowerTemplate = "Thêm mẫu hoa thất bại.";
            public const string CannotUpdateDeletedFlowerTemplate = "Không thể cập nhật mẫu hoa đã bị xóa.";
            public const string SynergyNotExistWhenUpdatingFlowerTemplate = "Synergy khi cập nhật mẫu hoa không tồn tại.";
            public const string FailedToUpdateFlowerTemplate = "Cập nhật mẫu hoa thất bại.";
            public const string FlowerTemplateAlreadyDeleted = "Mẫu hoa đã bị xóa trước đó.";
            public const string FailedToDeleteFlowerTemplate = "Xóa mẫu hoa thất bại.";
            public const string FlowerTemplateNotFoundById = "Mẫu hoa có ID '{0}' không tồn tại.";
            public const string SynergyIdRequired = "ID synergy là bắt buộc.";
            public const string InvalidSynergyIdFormat = "Định dạng ID synergy không hợp lệ.";
            public const string SynergyNotFound = "Không tìm thấy synergy.";
            public const string FailedToAddSynergy = "Thêm synergy thất bại. Vui lòng thử lại.";
            public const string CannotUpdateDeletedSynergy = "Không thể cập nhật synergy đã bị xóa.";
            public const string FailedToUpdateSynergy = "Cập nhật synergy thất bại. Vui lòng thử lại.";
            public const string SynergyAlreadyDeleted = "Synergy đã bị xóa trước đó.";
            public const string FailedToDeleteSynergy = "Xóa synergy thất bại.";
            public const string AccountAndPasswordRequired = "Tài khoản và mật khẩu là bắt buộc.";
            public const string InvalidAccountOrPassword = "Tài khoản hoặc mật khẩu không đúng.";
            public const string AccountDeleted = "Tài khoản đã bị xóa.";
            public const string AccountBanned = "Tài khoản đã bị cấm. Vui lòng liên hệ hỗ trợ.";
            public const string LoginFailed = "Đăng nhập thất bại do lỗi máy chủ. Vui lòng thử lại.";
            public const string EmailAlreadyInUse = "Email đã được sử dụng.";
            public const string UsernameAlreadyInUse = "Username đã được sử dụng.";
            public const string RegistrationFailed = "Đăng ký thất bại. Vui lòng thử lại.";
            public const string RefreshTokenRequired = "Refresh Token là bắt buộc.";
            public const string InvalidRefreshToken = "Refresh token không hợp lệ.";
            public const string InvalidOrExpiredRefreshToken = "Refresh token không hợp lệ hoặc đã hết hạn.";
            public const string FailedToRefreshToken = "Làm mới token thất bại. Vui lòng thử lại.";
            public const string InvalidUserId = "ID người dùng không hợp lệ.";
            public const string UserNotFound = "Không tìm thấy người dùng.";
            public const string OnlyPlayerCanBeBanned = "Chỉ người dùng có vai trò Player mới có thể bị cấm.";
            public const string UserAlreadyBanned = "Người dùng đã bị cấm trước đó.";
            public const string UserNotBanned = "Người dùng chưa bị cấm.";
            public const string FailedToBanUser = "Cấm người dùng thất bại. Vui lòng thử lại.";
            public const string FailedToUnbanUser = "Bỏ cấm người dùng thất bại. Vui lòng thử lại.";
            public const string OnlyPlayerCanBeUnbanned = "Chỉ người dùng có vai trò Player mới có thể bị bỏ cấm.";
            public const string OnlyPlayerCanUpdateProfile = "Chỉ người chơi mới có thể cập nhật thông tin cá nhân.";
            public const string InvalidCurrentPassword = "Mật khẩu hiện tại không đúng.";
            public const string FailedToChangePassword = "Đổi mật khẩu thất bại.";
            public const string FailedToUpdateProfile = "Cập nhật thông tin cá nhân thất bại.";
            public const string FailedToCreateUser = "Tạo người dùng thất bại.";
            public const string FailedToUpdateUser = "Cập nhật người dùng thất bại.";
            public const string CannotUpdateNonPlayerUser = "Chỉ có thể cập nhật người dùng có vai trò Player.";
            public const string NoChangesToUpdate = "Không có thay đổi.";
            public const string GardenNotFound = "Không tìm thấy vườn.";
            public const string PlotNotFound = "Không tìm thấy ô đất.";
            public const string PlotOccupied = "Ô đất đã có cây.";
            public const string PlotEmpty = "Ô đất chưa có cây.";
            public const string FlowerTemplateNotInInventory = "Hạt giống không có trong kho đồ.";
            public const string InsufficientItem = "Không đủ vật phẩm để thực hiện.";
            public const string CareOnCooldown = "Hành động chăm sóc đang trong thời gian hồi.";
            public const string InvalidPlotId = "ID ô đất không hợp lệ.";
            public const string InvalidCareAction = "Hành động chăm sóc không hợp lệ.";
            public const string InventoryNotFound = "Không tìm thấy kho đồ.";
            public const string InsufficientCurrency = "Không đủ tiền để mua vật phẩm này.";
            public const string ShopItemNotFound = "Không tìm thấy vật phẩm trong cửa hàng.";
            public const string HarvestFailed = "Thu hoạch thất bại.";
            public const string VitalityNotReady = "Sức sống chưa đầy. Vui lòng chờ thêm.";
            public const string VitalityAlreadyClaimed = "Sức sống đã được nhận bởi yêu cầu khác.";
            public const string VitalityRewardItemNotFound = "Không tìm thấy vật phẩm thưởng sức sống.";
            public const string OpenWeatherNotConfigured = "Dịch vụ thời tiết chưa được cấu hình.";
            public const string OpenWeatherRequestFailed = "Không thể lấy dữ liệu thời tiết từ dịch vụ bên ngoài.";
            public const string WeatherCityNotFound = "Không tìm thấy thành phố hoặc vị trí.";
            public const string InvalidTopUpAmount = "Số coin nạp phải lớn hơn 0.";
            public const string InsufficientDecorQuantity = "Không đủ số lượng trang trí trong kho.";
            public const string DecoPlacementNotFound = "Không tìm thấy vị trí trang trí.";
            public const string NotADecorItem = "Vật phẩm này không phải trang trí.";
            public const string InvalidSceneName = "Tên scene không hợp lệ. Chấp nhận: garden, school.";
            public const string UserEmailNotFound = "Không tìm thấy người dùng với email này.";
            public const string FailedToTopUpCoin = "Nạp coin thất bại. Vui lòng thử lại.";
            public const string FailedToUpdateAvatarIndex = "Cập nhật avatar thất bại. Vui lòng thử lại.";
            public const string FailedToUpdateCharacterIndex = "Cập nhật nhân vật thất bại. Vui lòng thử lại.";
            public const string CharacterAlreadyOwned = "Bạn đã sở hữu nhân vật này rồi.";
            public const string CharacterNotOwned = "Bạn chưa sở hữu nhân vật này.";
            public const string InitialCharacterAlreadySelected = "Bạn đã chọn nhân vật ban đầu rồi.";
            public const string DailyTaskNotFound = "Không tìm thấy nhiệm vụ.";
            public const string RewardItemIdNotFound = "RewardItemId không tồn tại trong danh sách vật phẩm.";
            public const string RewardItemQtyMustBePositiveWhenItemSet = "RewardItemQty phải lớn hơn 0 khi đã chọn RewardItemId.";
            public const string CoinPackageNotFound = "Không tìm thấy gói nạp coin.";
            public const string CoinPackageInactive = "Gói nạp coin hiện không khả dụng.";
            public const string PaymentOrderNotFound = "Không tìm thấy đơn nạp coin.";
            public const string FailedToCreatePaymentOrder = "Tạo đơn nạp coin thất bại. Vui lòng thử lại.";
            public const string PayOsNotConfigured = "Dịch vụ thanh toán chưa được cấu hình.";
            public const string InvalidWebhookSignature = "Chữ ký webhook không hợp lệ.";
            public const string GiftCodeNotFound = "Không tìm thấy gift code.";
            public const string GiftCodeExpired = "Gift code đã hết hạn.";
            public const string GiftCodeInactive = "Gift code không còn hoạt động.";
            public const string GiftCodeAlreadyRedeemed = "Bạn đã đổi gift code này rồi.";
            public const string GiftCodeQuotaExceeded = "Gift code đã hết lượt sử dụng.";
            public const string GiftCodeAlreadyExists = "Mã gift code đã tồn tại.";
            public const string GiftCodeRewardsRequired = "Gift code phải có ít nhất một phần thưởng.";
            public const string GiftCodeRewardRefIdInvalid = "RefId của phần thưởng không hợp lệ.";
            public const string GiftCodeRedeemConflict = "Xảy ra xung đột khi đổi gift code. Vui lòng thử lại.";
            public const string ShopItemPriceInvalid = "Giá phải lớn hơn hoặc bằng 0.";
            public const string ShopItemPrefixInvalid = "Định dạng prefixedId không hợp lệ.";
            public const string ShopItemPriceConflict = "Giá vừa được cập nhật bởi người khác. Vui lòng thử lại.";
            public const string CharacterConfigNotFound = "Không tìm thấy cấu hình nhân vật.";
            public const string CoinPackagePriceInvalid = "Giá VND phải lớn hơn 0.";
            public const string CoinPackageCoinAmountInvalid = "Số lượng coin phải lớn hơn 0.";
            public const string FailedToCreateCoinPackage = "Tạo gói nạp coin thất bại. Vui lòng thử lại.";
            public const string FailedToUpdateCoinPackage = "Cập nhật gói nạp coin thất bại. Vui lòng thử lại.";
            public const string FailedToDeleteCoinPackage = "Xóa gói nạp coin thất bại. Vui lòng thử lại.";
            public const string FailedToDeleteUser = "Xóa người dùng thất bại. Vui lòng thử lại.";
            public const string CannotDeleteUserWithRelatedData = "Không thể xóa người dùng vì còn dữ liệu liên quan (vườn, kho đồ...). Hãy xóa dữ liệu liên quan trước.";
        }

        public static class Roles
    {
        public const string Player = "Player";
        public const string Admin = "Admin";
        public const string SuperAdmin = "SuperAdmin";
    }

    public static class Exception
        {
            public const string ValidationFailed = "Xác thực dữ liệu thất bại.";
            public const string Unauthorized = "Truy cập bị từ chối.";
            public const string ResourceNotFound = "Không tìm thấy tài nguyên.";
            public const string DatabaseConflict = "Xảy ra xung đột khi cập nhật cơ sở dữ liệu.";
            public const string RequestTimeout = "Thao tác đã bị hủy hoặc hết thời gian chờ.";
            public const string NotImplemented = "Tính năng này chưa được hỗ trợ.";
            public const string ExternalRequestFailed = "Yêu cầu đến dịch vụ bên ngoài thất bại.";
            public const string InternalServerError = "Đã xảy ra lỗi hệ thống.";
        }
    }
}

