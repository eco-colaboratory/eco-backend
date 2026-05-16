using System.Security.Cryptography;
using System.Text;


namespace Application.Helpers
{
    public static class RefreshTokenHelper
    {
        // Lấy động để tránh lỗi nếu biến môi trường bị null hoặc được load sau khi class init
        private static string JwtKey => Environment.GetEnvironmentVariable("JWT_KEY") ?? "default_secret_key_to_prevent_crash";
        //refresh token expire after 7 days
        public static string JwtExpireDays => Environment.GetEnvironmentVariable("JWT_EXPIRY_DAYS") ?? "7";

        public static string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(randomBytes);
        }

        public static string HashRefreshToken(string refreshTokenString)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(JwtKey);
            
            // Chuyển trực tiếp string sang byte[] thay vì Convert.FromBase64String
            // Tránh văng exception (FormatException) nếu token gửi lên từ FE bị sai định dạng Base64
            byte[] tokenBytes = Encoding.UTF8.GetBytes(refreshTokenString);

            using var hmac = new HMACSHA512(keyBytes);
            byte[] hashTokenBytes = hmac.ComputeHash(tokenBytes);

            return Convert.ToBase64String(hashTokenBytes);
        }

        public static bool VerifyRefreshToken(string inputToken, string storedHashedToken)
        {
            try
            {
                string hashedInput = HashRefreshToken(inputToken);

                byte[] a = Convert.FromBase64String(hashedInput);
                byte[] b = Convert.FromBase64String(storedHashedToken);

                // Constant-time comparison to prevent timing attacks
                return CryptographicOperations.FixedTimeEquals(a, b);
            }
            catch
            {
                // Bắt lỗi nếu storedHashedToken lưu trong DB bị sai định dạng chuẩn Base64
                return false;
            }
        }
    }
}
