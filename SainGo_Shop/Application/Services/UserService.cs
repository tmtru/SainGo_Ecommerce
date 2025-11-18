using Application.Common.Pagination;
using Application.Common.UnitOfWork;
using Application.Dtos;
using Application.Repositories;
using Application.Repository;
using Domain.Entities.Users;
using Domain.Entities.Users.Enums;
using Domain.Modals.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;


        public UserService(IUserRepository userRepository) 
        { 
            _userRepository = userRepository;
        }
        public async Task<UserProfileDto> GetProfileAsync(string userId)
        {
            if (userId == null)
            {
                throw new ArgumentNullException("userId");
            }
            var user = await _userRepository.GetByIdAsync(userId);
            var userDto = new UserProfileDto
            {
                UserId = userId,
                AvatarUrl = user.AvatarUrl,
                Dob = user.Dob,
                Email = user.Email,
                FullName = user.FullName,
                Gender = user.Gender,
                IsVerified = user.IsVerified,
                Phone = user.Phone,
                RoleName = user.Role.RoleName,

            };
            return userDto;
        }
        public async Task<bool> UpdateProfileAsync(string userId, UpdateUserProfileDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            if (!string.IsNullOrWhiteSpace(dto.FullName))
                user.FullName = dto.FullName;

            if (!string.IsNullOrWhiteSpace(dto.Gender))
                user.Gender = dto.Gender;

            if (!string.IsNullOrWhiteSpace(dto.Phone))
                user.Phone = dto.Phone;

            if (dto.Dob != null)
                user.Dob = dto.Dob;

            if (!string.IsNullOrWhiteSpace(dto.AvatarUrl))
                user.AvatarUrl = dto.AvatarUrl;

            await _userRepository.UpdateAsync(user);
            return true;
        }
		public async Task<PagingResult<UserProfileDto>> GetFilteredUsersAsync(UserFilterDto dto)
		{
			var result = await _userRepository.GetUsersPaginatedAsync(dto);

			var mapped = result.Items.Select(u => new UserProfileDto
			{
				UserId = u.UserId,
				AvatarUrl = u.AvatarUrl,
				Dob = u.Dob,
				Email = u.Email,
				FullName = u.FullName,
				Gender = u.Gender,
				IsVerified = u.IsVerified,
				Phone = u.Phone,
				RoleName = u.Role?.RoleName ?? "N/A"
				,
				isActive = !(u.IsDeleted == (ulong)UserStatus.Inactive)
			}).ToList();

			return new PagingResult<UserProfileDto>(
				mapped,
				result.TotalItems,
				result.CurrentPage,
				result.PageSize
			);
		}
		public async Task<bool> SetUserActiveStatusAsync(string userId, bool isActive)
		{
			return await _userRepository.SetUserActiveStatusAsync(userId, isActive);
		}
		public async Task<bool> SetUserRoleAsync(string userId, string roleId)
		{
			return await _userRepository.SetUserRoleAsync(userId, roleId);
		}

		public async Task<UserProfileDto?> GetUserDetailAsync(string userId)
		{
			var user = await _userRepository.GetByIdAsync(userId);
			if (user == null) return null;

			return new UserProfileDto
			{
				UserId = user.UserId,
				AvatarUrl = user.AvatarUrl,
				Dob = user.Dob,
				Email = user.Email,
				FullName = user.FullName,
				Gender = user.Gender,
				IsVerified = user.IsVerified,
				Phone = user.Phone,
				RoleName = user.Role?.RoleName ?? "N/A"
			};
		}

	}
}
