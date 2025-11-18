using Application.Repository;
using Application.Services.Security;
using AutoMapper;
using Domain.Entities.Users.Enums;
using Domain.Modals.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using User = Domain.Modals.Users.User;
using DbUser = Infrastructure.Models.User;
using Infrastructure.Data;
using Application.Common.Pagination;
using Infrastructure.Services.Pagination;
using Application.Dtos;
namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SaingomartContext _dbContext;
        private IMapper _mapper;

        public UserRepository(SaingomartContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
		public async Task<User?> GetUserByEmailForLoginAsync(string email)
		{
			var user = await _dbContext.Users
				.Include(u => u.Role)
				.Where(u =>
					u.Email == email &&
					u.IsDeleted.HasValue &&
					u.IsDeleted.Value == (ulong)UserStatus.Inactive &&
					u.IsVerified.Value == (ulong)UserStatus.Active)
				.FirstOrDefaultAsync();
            if (user == null) {
				return null; // Người dùng không tồn tại hoặc không hoạt động
			}
			return _mapper.Map<User>(user); // Chuyển đổi sang đối tượng User
		}

		public async Task<User?> GetUserByEmailWithVerificationTokensAsync(string email)
		{
			var user = await _dbContext.Users
				.Include(u => u.Useremailverificationtokens)
				.FirstOrDefaultAsync(u =>
					u.Email == email &&
					u.IsDeleted.Value == (ulong)UserStatus.Active);

            if (user == null) { return null; }
			return _mapper.Map<User>(user); // Chuyển đổi sang đối tượng User
		}


		public async Task<User?> GetUserByEmailBasicAsync(string email)
		{
			var user = await _dbContext.Users
				.FirstOrDefaultAsync(u =>
					u.Email == email &&
					u.IsDeleted.Value == (ulong)UserStatus.Active);
			if (user == null) { return null; }
			return _mapper.Map<User>(user); // Chuyển đổi sang đối tượng User
		}






		// Thêm người dùng mới vào cơ sở dữ liệu
		public async Task AddAsync(User user)
        {
            var dbUser = _mapper.Map<DbUser>(user);

            await _dbContext.Users.AddAsync(dbUser);
            await _dbContext.SaveChangesAsync();
        }

        // Xóa người dùng theo UserId
        public async Task DeleteAsync(string userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);

            if (user != null)
            {
                _dbContext.Users.Remove(user);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Lấy tất cả người dùng
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            var users = await _dbContext.Users
                .Include(u => u.Role)
                .ToListAsync();

            return _mapper.Map<IEnumerable<User>>(users);
        }


        // Lấy người dùng theo UserId
        public async Task<User?> GetByIdAsync(string userId)
        {
            var u = await _dbContext.Users
                .Where(u => u.UserId == userId && u.IsDeleted == (ulong)UserStatus.Inactive) // tìm theo UserId và chưa bị xóa
                .Include(u => u.Role)
                .FirstOrDefaultAsync();

            return u != null ? _mapper.Map<User>(u) : null;
        }

		// Cập nhật thông tin người dùng
		public async Task UpdateAsync(User user)
		{
			var entity = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == user.UserId);
			if (entity == null) return;

			_mapper.Map(user, entity); // Map từ Domain → Entity
			entity.LastUpdate = DateTime.Now;

			await _dbContext.SaveChangesAsync();
		}

		public async Task<bool> UpdateIsVerify(string userId, bool isVerify)
		{
			var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
			if (user == null) return false;
			user.IsVerified = isVerify ? 1UL : 0UL;
			user.LastUpdate = DateTime.Now;
			_dbContext.Users.Update(user);
			return await _dbContext.SaveChangesAsync() > 0;

		}

		public async Task<IEnumerable<User>> GetUsersWithFilterAsync(string? email, string? name, string? roleId, bool? isActive)
		{
			var query = _dbContext.Users.Include(u => u.Role).AsQueryable();

			if (!string.IsNullOrEmpty(email))
				query = query.Where(u => u.Email != null && u.Email.Contains(email));

			if (!string.IsNullOrEmpty(name))
				query = query.Where(u => u.FullName != null && u.FullName.Contains(name));

			if (!string.IsNullOrEmpty(roleId))
				query = query.Where(u => u.RoleId == roleId);

			if (isActive.HasValue)
				query = query.Where(u => u.IsDeleted == (ulong)(isActive.Value ? UserStatus.Inactive : UserStatus.Active));

			var users = await query.ToListAsync();
			return _mapper.Map<IEnumerable<User>>(users);
		}
		public async Task<bool> SetUserActiveStatusAsync(string userId, bool isActive)
		{
			var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
			if (user == null) return false;

			user.IsDeleted = isActive ? (ulong)UserStatus.Inactive : (ulong)UserStatus.Active;
			user.LastUpdate = DateTime.Now;
			_dbContext.Users.Update(user);

			return await _dbContext.SaveChangesAsync() > 0;
		}
		public async Task<bool> SetUserRoleAsync(string userId, string roleId)
		{
			var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
			if (user == null) return false;

			user.RoleId = roleId;
			user.LastUpdate = DateTime.Now;
			_dbContext.Users.Update(user);

			return await _dbContext.SaveChangesAsync() > 0;
		}

		public async Task<User?> GetUserDetailByIdAsync(string userId)
		{
			var u = await _dbContext.Users
							.Where(u => u.UserId == userId) 
							.Include(u => u.Role)
							.FirstOrDefaultAsync();

			return u != null ? _mapper.Map<User>(u) : null;
		}

		public async Task<PagingResult<User>> GetUsersPaginatedAsync(UserFilterDto request)
		{
			var query = _dbContext.Users
				.AsNoTracking()
				.Include(u => u.Role)
				.AsQueryable();

			if (!string.IsNullOrWhiteSpace(request.Keyword))
			{
				string keyword = request.Keyword.Trim();
				query = query.Where(u =>
					(u.FullName != null && u.FullName.Contains(keyword)) ||
					(u.Email != null && u.Email.Contains(keyword)));
			}

			if (!string.IsNullOrWhiteSpace(request.RoleId))
			{
				query = query.Where(u => u.RoleId == request.RoleId);
			}

			if (request.IsActive.HasValue)
			{
				var expected = request.IsActive.Value ? (ulong)UserStatus.Inactive : (ulong)UserStatus.Active;
				query = query.Where(u => u.IsDeleted == expected);
			}
			if (!string.IsNullOrWhiteSpace(request.SortBy))
			{
				bool desc = request.SortDesc;
				query = request.SortBy.ToLower() switch
				{
					"fullname" => desc ? query.OrderByDescending(u => u.FullName) : query.OrderBy(u => u.FullName),
					"createddate" => desc ? query.OrderByDescending(u => u.CreatedDate) : query.OrderBy(u => u.CreatedDate),
					"lastlogin" => desc ? query.OrderByDescending(u => u.LastLogin) : query.OrderBy(u => u.LastLogin),
					_ => query.OrderByDescending(u => u.LastUpdate)
				};
			}
			else
			{
				query = query.OrderByDescending(u => u.LastUpdate);
			}

			var pagedEntities = await query.ToPagingResultAsync(request.PageNumber, request.PageSize);

			var mappedItems = _mapper.Map<List<User>>(pagedEntities.Items);

			return new PagingResult<User>(
				mappedItems,
				pagedEntities.TotalItems,
				pagedEntities.CurrentPage,
				pagedEntities.PageSize
			);
		}
	}
}
