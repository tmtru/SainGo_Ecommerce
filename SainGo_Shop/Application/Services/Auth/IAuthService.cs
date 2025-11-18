using Application.Dtos;
using Application.Dtos.Auth;
using Application.Dtos.User;

namespace Application.Services.Auth
{
    public interface IAuthService
    {
        Task<LoginResult?> LoginAsync(LoginRequest request);
        Task<LoginResult?> RefreshTokenAsync(string? refreshToken);
        Task<string?> RegisterAsync(RegisterUserDto registerDto);

        Task<LoginResult?> VerifyEmailAsync(string token);

		Task<string?> ResendVerificationEmailAsync(string email);
	}

}
