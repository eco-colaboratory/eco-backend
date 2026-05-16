using Domain.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Helpers
{
    public static class JwtHelper
    {
        private static readonly string JwtKey = Environment.GetEnvironmentVariable("JWT_KEY")!;
        private static readonly string JwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")!;
        private static readonly string JwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")!;
        private static readonly string JwtExpireMinutes = Environment.GetEnvironmentVariable("JWT_EXPIRY_MINUTES")!;

        public static string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("username", user.Username),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            double expiryMinutes = double.TryParse(JwtExpireMinutes, out var parsedMinutes) ? parsedMinutes : 15;

            var tokenDescriptor = new JwtSecurityToken(
                issuer: JwtIssuer,
                audience: JwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
