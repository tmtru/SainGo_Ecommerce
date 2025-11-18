using Application.Common.Pagination;
using Application.Dtos;
using Domain.Modals.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repository
{

    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(string userId);
        Task<IEnumerable<User>> GetAllAsync();
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(string userId);

		Task<User?> GetUserByEmailForLoginAsync(string email);
		Task<User?> GetUserByEmailWithVerificationTokensAsync(string email);
		Task<User?> GetUserByEmailBasicAsync(string email);
        Task<bool> UpdateIsVerify(string userId, bool isVerify);

		Task<IEnumerable<User>> GetUsersWithFilterAsync(string? email, string? name, string? roleId, bool? isActive);
		Task<bool> SetUserActiveStatusAsync(string userId, bool isActive);
		Task<bool> SetUserRoleAsync(string userId, string roleId);
		Task<User?> GetUserDetailByIdAsync(string userId);
		Task<PagingResult<User>> GetUsersPaginatedAsync(UserFilterDto userFilterDto);


	}

}
