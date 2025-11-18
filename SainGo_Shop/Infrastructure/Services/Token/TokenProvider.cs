using Application.Services.Security; // Đảm bảo namespace này chứa ITokenProvider
using Domain.Modals.Users; // Đảm bảo namespace này chứa User entity
using Microsoft.Extensions.Configuration; // Vẫn cần IConfiguration cho constructor (nếu bạn muốn)
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options; 
using Infrastructure.Services.Token;
using Domain.Entities.Users;

namespace Infrastructure.Services.Token 
{
    internal sealed class TokenProvider : ITokenProvider
    {
        private readonly JwtSettings _jwtSettings; 
        private readonly IRefreshTokenGenerator _refreshTokenGenerator; 

        public TokenProvider(IOptions<JwtSettings> jwtSettingsOptions, IRefreshTokenGenerator refreshTokenGenerator)
        {
            _jwtSettings = jwtSettingsOptions.Value; 
            _refreshTokenGenerator = refreshTokenGenerator;
        }

        public string CreateAccessToken(User user)
        {
            // Sử dụng _jwtSettings.Secret
            string secretKey = _jwtSettings.Secret ?? throw new InvalidOperationException("Secret key not configured in JwtSettings.");
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId),
                new Claim(ClaimTypes.NameIdentifier, user.UserId),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("email_verified", user.IsVerified ? "true" : "false"),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
            };

            if (user.Role != null && !string.IsNullOrEmpty(user.Role.RoleName))
            {
                claims.Add(new Claim(ClaimTypes.Role, user.Role.RoleName));
            }


            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiration),
                SigningCredentials = credentials,
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            string token = tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));

            return token;
        }

        public UserToken CreateRefreshToken()
        {
            return _refreshTokenGenerator.GenerateRefreshToken();
        }
    }
}