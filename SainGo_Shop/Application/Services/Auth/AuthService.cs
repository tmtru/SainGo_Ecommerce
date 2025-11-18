using Application.Common.UnitOfWork;
using Application.Dtos;
using Application.Dtos.Auth;
using Application.Dtos.User;
using Application.Repositories;
using Application.Repository;
using Application.Services.Common;
using Application.Services.Security;
using Domain.Entities.Users;
using Domain.Modals.Users;

namespace Application.Services.Auth
{
	public class AuthService : IAuthService
	{
		private readonly IUserRepository _userRepository;
		private readonly IUserTokenRepository _userTokenRepository;
		private readonly ITokenProvider _tokenProvider;
		private readonly IPasswordHashingService _passwordHashingService;
		private readonly IRefreshTokenGenerator _refreshTokenGenerator;
		private readonly ICookieService _cookieService;
		private readonly IRoleRepository _roleRepository;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserEmailVerificationTokenRepository _userEmailVerificationTokenRepository;
		private readonly IEmailService _emailService;

		public AuthService(
			IUserRepository userRepository,
			IRoleRepository roleRepository,
			IUserTokenRepository userTokenRepository,
			ITokenProvider tokenProvider,
			IPasswordHashingService passwordHashingService,
			IRefreshTokenGenerator refreshTokenGenerator,
			ICookieService cookieService,
			IUnitOfWork unitOfWork,
			IEmailService emailService,
			IUserEmailVerificationTokenRepository userEmailVerificationTokenRepository
			)
		{
			_userRepository = userRepository;
			_roleRepository = roleRepository;
			_userTokenRepository = userTokenRepository;
			_tokenProvider = tokenProvider;
			_passwordHashingService = passwordHashingService;
			_refreshTokenGenerator = refreshTokenGenerator;
			_cookieService = cookieService;
			_unitOfWork = unitOfWork;
			_emailService = emailService;
			_userEmailVerificationTokenRepository = userEmailVerificationTokenRepository;

		}

		public async Task<LoginResult?> LoginAsync(LoginRequest request)
		{
			var user = await _userRepository.GetUserByEmailForLoginAsync(request.Email);

			if (user == null)
				return null; 
			if (user.IsDeleted != Domain.Entities.Users.Enums.UserStatus.Active)
				return null; 
			if (!user.IsVerified)
				return null;


			if (user == null || !_passwordHashingService.Verify(request.Password, user.PasswordHash, user.PasswordSalt))
				return null; 

			var userToken = _refreshTokenGenerator.GenerateRefreshToken();
			var refreshToken = userToken.Token;
			var refreshTokenExpiration = userToken.ExpiryDate;

			//_cookieService.SetHttpOnlyCookie("REFRESH_TOKEN", refreshToken, refreshTokenExpiration);

			var token = _tokenProvider.CreateAccessToken(user);
			if (token == null)
				return null; // Không thể tạo token
							 // Lưu refresh token vào cơ sở dữ liệu
			userToken.UserId = user.UserId;
			await _userTokenRepository.AddAsync(userToken);
			await _unitOfWork.SaveChangesAsync();
			return new LoginResult
			{
				AccessToken = token,
				RefreshToken = refreshToken
			};
		}

		public async Task<LoginResult?> RefreshTokenAsync(string? refreshToken)
		{
			if (string.IsNullOrEmpty(refreshToken))
				return null;

			var userToken = await _userTokenRepository.GetByTokenAsync(refreshToken);

			if (userToken == null || userToken.IsRevoked || userToken.ExpiryDate < DateTime.UtcNow)
				return null;

			var user = await _userTokenRepository.GetUserByTokenAsync(refreshToken);
			if (user == null)
				return null;

			var newUserToken = _refreshTokenGenerator.GenerateRefreshToken();
			newUserToken.Id = Guid.NewGuid(); // Tạo ID mới cho token

			//_cookieService.SetHttpOnlyCookie("REFRESH_TOKEN", newUserToken.Token, newUserToken.ExpiryDate);

			var newAccessToken = _tokenProvider.CreateAccessToken(user);

			if (newAccessToken == null)
				return null;

			await _userTokenRepository.RevokeTokenAsync(refreshToken);
			newUserToken.UserId = user.UserId;
			await _userTokenRepository.AddAsync(newUserToken);
			await _unitOfWork.SaveChangesAsync();
			return new LoginResult
			{
				AccessToken = newAccessToken,
				RefreshToken = newUserToken.Token
			};

		}
		public async Task<string?> RegisterAsync(RegisterUserDto dto)
		{
			var existing = await _userRepository.GetUserByEmailBasicAsync(dto.Email);

			if (existing != null)
			{
				// Email đã tồn tại
				if (existing.IsVerified)
					return "Email đã được đăng ký."; // Không cho phép trùng

				// Nếu chưa xác minh: cập nhật lại thông tin và gửi lại mã
				existing.FullName = dto.FullName;
				existing.UserName = dto.UserName;
				existing.Dob = dto.Dob;
				existing.Phone = dto.Phone;
				existing.Gender = dto.Gender;

				var (hash, salt) = _passwordHashingService.Hash(dto.Password);
				existing.PasswordHash = hash;
				existing.PasswordSalt = salt;

				var newToken = new UserEmailToken
				{
					UserId = existing.UserId,
					Token = new Random().Next(100000, 999999).ToString(),
					ExpiryDate = DateTime.UtcNow.AddHours(24),
					CreatedDate = DateTime.UtcNow,
					IsUsed = false
				};

				await _userEmailVerificationTokenRepository.AddAsync(newToken);

				var subject = "Mã xác thực tài khoản SaingoMart";
				var body = $@"
<p>Chào {existing.FullName},</p>
<p>Bạn đã đăng ký tài khoản tại <b>SaingoMart</b> nhưng chưa xác thực.</p>
<p>Mã xác thực mới của bạn là: <strong style='font-size: 18px;'>{newToken.Token}</strong></p>
<p>Mã có hiệu lực trong vòng 24 giờ.</p>
";

				await _emailService.SendEmailAsync(existing.Email, subject, body);
				await _unitOfWork.SaveChangesAsync();
				return null;
			}

			// Trường hợp chưa có email nào → tạo mới
			var (newHash, newSalt) = _passwordHashingService.Hash(dto.Password);

			var role = await _roleRepository.GetByNameAsync("Customer");
			if (role == null)
				return "Không tìm thấy vai trò mặc định.";

			var newUser = new User
			{
				UserId = Guid.NewGuid().ToString(),
				UserName = dto.UserName,
				Email = dto.Email,
				PasswordHash = newHash,
				PasswordSalt = newSalt,
				Dob = dto.Dob,
				FullName = dto.FullName,
				Phone = dto.Phone,
				Gender = dto.Gender,
				RoleId = role.RoleId,
				IsVerified = false,
				IsDeleted = Domain.Entities.Users.Enums.UserStatus.Active,
			};

			await _userRepository.AddAsync(newUser);

			var verifyToken = new UserEmailToken
			{
				UserId = newUser.UserId,
				Token = new Random().Next(100000, 999999).ToString(),
				ExpiryDate = DateTime.UtcNow.AddHours(24),
				CreatedDate = DateTime.UtcNow,
				IsUsed = false
			};

			await _userEmailVerificationTokenRepository.AddAsync(verifyToken);

			var subjectNew = "Mã xác thực tài khoản SaingoMart";
			var bodyNew = $@"
<p>Chào {newUser.FullName},</p>
<p>Cảm ơn bạn đã đăng ký tài khoản tại <b>SaingoMart</b>.</p>
<p>Mã xác thực của bạn là: <strong style='font-size: 18px;'>{verifyToken.Token}</strong></p>
<p>Vui lòng nhập mã này trên trang xác thực để hoàn tất đăng ký.</p>
<p>Mã có hiệu lực trong vòng 24 giờ.</p>
";

			await _emailService.SendEmailAsync(newUser.Email, subjectNew, bodyNew);
			await _unitOfWork.SaveChangesAsync();

			return null;
		}

		private async Task<LoginResult> GenerateLoginResultAsync(User user)
		{
			var refreshTokenEntity = _refreshTokenGenerator.GenerateRefreshToken();
			refreshTokenEntity.UserId = user.UserId;

			var accessToken = _tokenProvider.CreateAccessToken(user);

			await _userTokenRepository.AddAsync(refreshTokenEntity);
			return new LoginResult
			{
				AccessToken = accessToken,
				RefreshToken = refreshTokenEntity.Token
			};
		}

		public async Task<LoginResult?> VerifyEmailAsync(string token)
		{
			if (string.IsNullOrWhiteSpace(token))
				return null;

			var tokenRecord = await _userEmailVerificationTokenRepository.GetByTokenAsync(token);

			if (tokenRecord == null || tokenRecord.IsUsed || tokenRecord.ExpiryDate < DateTime.UtcNow)
				return null;

			var user = await _userRepository.GetByIdAsync(tokenRecord.UserId);
			if (user == null)
				return null;

			if (user.IsVerified)
			{
				var tokenResult = await GenerateLoginResultAsync(user);
				return tokenResult;
			}

			user.IsVerified = true;
			await _userRepository.UpdateIsVerify(user.UserId, true);
			await _userEmailVerificationTokenRepository.MarkAsUsedAsync(token);

			var loginResult = await GenerateLoginResultAsync(user);

			await _unitOfWork.SaveChangesAsync();

			return loginResult;
		}

		public async Task<string?> ResendVerificationEmailAsync(string email)
		{
			if (string.IsNullOrWhiteSpace(email))
				return "Email không hợp lệ.";

			var user = await _userRepository.GetUserByEmailWithVerificationTokensAsync(email);


			if (user == null)
				return "Không tìm thấy người dùng.";

			if (user.IsVerified)
				return "Tài khoản đã được xác minh.";

			var lastSent = await _userEmailVerificationTokenRepository.GetLastSentTimeAsync(user.UserId);
			if (lastSent != null && (DateTime.UtcNow - lastSent.Value).TotalSeconds < 60)
				return "Vui lòng chờ ít nhất 60 giây trước khi gửi lại email xác minh.";

			var token = new Random().Next(100000, 999999).ToString();
			var emailToken = new UserEmailToken
			{
				Id = Guid.NewGuid(),
				UserId = user.UserId,
				Token = token,
				ExpiryDate = DateTime.UtcNow.AddMinutes(15),
				IsUsed = false,
				CreatedDate = DateTime.UtcNow
			};

			await _userEmailVerificationTokenRepository.AddAsync(emailToken);


			var subject = "Mã xác thực tài khoản SaingoMart";
			var body = $@"
				<p>Chào {user.FullName},</p>
				<p>Cảm ơn bạn đã đăng ký tài khoản tại <b>SaingoMart</b>.</p>
				<p>Mã xác thực của bạn là: <strong style='font-size: 18px;'>{token}</strong></p>
				<p>Vui lòng nhập mã này trên trang xác thực để hoàn tất đăng ký.</p>
				<p>Mã có hiệu lực trong vòng 24 giờ.</p>
			";

			await _emailService.SendEmailAsync(user.Email, subject, body);

			return null;
		}


	}

}
