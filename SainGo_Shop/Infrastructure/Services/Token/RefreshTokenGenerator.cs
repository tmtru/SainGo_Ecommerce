using Application.Services.Security;
using Domain.Entities.Users;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Token
{
    public class RefreshTokenGenerator : IRefreshTokenGenerator
    {
        private readonly IOptions<JwtSettings> _jwtSettings; // <-- Inject JwtSettings

        public RefreshTokenGenerator(IOptions<JwtSettings> jwtSettings) // <-- Cập nhật constructor
        {
            _jwtSettings = jwtSettings;
        }

        // Cập nhật tên phương thức và kiểu trả về
        public UserToken GenerateRefreshToken()
        {
            var randomNumber = new byte[32];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }

            var refreshTokenString = Convert.ToBase64String(randomNumber)
                                   .Replace('+', '-')
                                   .Replace('/', '_')
                                   .Replace("=", "");

            // Tính toán thời gian hết hạn dựa trên JwtSettings
            var refreshTokenExpiration = DateTime.UtcNow.AddDays(_jwtSettings.Value.RefreshTokenExpiration);

            return new UserToken
            {
                Token = refreshTokenString,
                ExpiryDate = refreshTokenExpiration
            };
        }
    }
}
