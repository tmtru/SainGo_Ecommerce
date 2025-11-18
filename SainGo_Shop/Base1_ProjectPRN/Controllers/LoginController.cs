using Application.Dtos;
using Application.Dtos.Auth;
using Application.Dtos.Common;
using Application.Dtos.User;
using Application.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Base1_ProjectPRN.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IAuthService _authService;

        public LoginController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Ok(new ApiResponse<object>(
                    success: false,
                    message: "Email và mật khẩu không được để trống.",
                    data: null,
                    statusCode: 400));
            }

            var token = await _authService.LoginAsync(request);

            if (token == null)
            {
                return Ok(new ApiResponse<object>(
                    success: false,
                    message: "Đăng nhập thất bại. Email hoặc mật khẩu không đúng.",
                    data: null,
                    statusCode: 400));
            }

            return Ok(new ApiResponse<object>(
                success: true,
                message: "Đăng nhập thành công",
                data: token,
                statusCode: 200));
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken.refreshToken))
            {
                return Ok(new ApiResponse<object>(
                    success: false,
                    message: "Refresh token không được để trống.",
                    data: null,
                    statusCode: 400));
            }

            var loginResult = await _authService.RefreshTokenAsync(refreshToken.refreshToken);

            if (string.IsNullOrEmpty(loginResult.AccessToken))
            {
                return Ok(new ApiResponse<object>(
                    success: false,
                    message: "Refresh token không hợp lệ hoặc đã hết hạn.",
                    data: null,
                    statusCode: 401));
            }

            return Ok(new ApiResponse<object>(
                success: true,
                message: "Làm mới token thành công",
                data: loginResult,
                statusCode: 200));
        }

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password) || string.IsNullOrWhiteSpace(dto.UserName))
			{
				return Ok(new ApiResponse<object>(
					success: false,
					message: "Email, mật khẩu và tên người dùng là bắt buộc.",
					data: null,
					statusCode: 400));
			}

			var result = await _authService.RegisterAsync(dto);

			if (result != null)
			{
				return Ok(new ApiResponse<object>(
					success: false,
					message: result,
					data: null,
					statusCode: 400));
			}

			return Ok(new ApiResponse<object>(
				success: true,
				message: "Đăng ký tài khoản thành công. Vui lòng kiểm tra email để xác minh.",
				data: null,
				statusCode: 200));
		}

		[HttpGet("verify-email")]
		[AllowAnonymous]
		public async Task<IActionResult> VerifyEmail([FromQuery] string token)
		{
			if (string.IsNullOrWhiteSpace(token))
			{
				return Ok(new ApiResponse<object>(
					success: false,
					message: "Token xác minh không hợp lệ.",
					data: null,
					statusCode: 400));
			}

			var loginResult = await _authService.VerifyEmailAsync(token);
			if (loginResult == null)
			{
				return Ok(new ApiResponse<object>(
					success: false,
					message: "Token không hợp lệ hoặc đã hết hạn.",
					data: null,
					statusCode: 400));
			}

			return Ok(new ApiResponse<object>(
				success: true,
				message: "Xác minh email thành công.",
				data: loginResult,
				statusCode: 200));
		}
		[HttpPost("resend-verification")]
		[AllowAnonymous]
		public async Task<IActionResult> ResendVerification([FromBody] ResendEmailRequest dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Email))
			{
				return Ok(new ApiResponse<object>(
					success: false,
					message: "Email không được để trống.",
					data: null,
					statusCode: 400));
			}

			var result = await _authService.ResendVerificationEmailAsync(dto.Email);
			if (result != null)
			{
				return Ok(new ApiResponse<object>(
					success: false,
					message: result,
					data: null,
					statusCode: 400));
			}

			return Ok(new ApiResponse<object>(
				success: true,
				message: "Đã gửi lại email xác minh.",
				data: null,
				statusCode: 200));
		}



	}
}

