using Application.Common.Pagination;
using Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IUserService
    {
        Task<UserProfileDto?> GetProfileAsync(string userId);
        Task<bool> UpdateProfileAsync(string userId, UpdateUserProfileDto dto);

		Task<PagingResult<UserProfileDto>> GetFilteredUsersAsync(UserFilterDto dto);
		Task<bool> SetUserActiveStatusAsync(string userId, bool isActive);
		Task<bool> SetUserRoleAsync(string userId, string roleId);
		Task<UserProfileDto?> GetUserDetailAsync(string userId);

	}
}
