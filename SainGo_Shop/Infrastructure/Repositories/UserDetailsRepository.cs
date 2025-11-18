using Application.Common.UnitOfWork;
using Application.Repositories;
using AutoMapper;
using Domain.Entities.Users;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
	public class UserDetailsRepository : IUserDetailsRepository
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly SaingomartContext _dbContext;
		private readonly IMapper _mapper;
		public UserDetailsRepository(IUnitOfWork unitOfWork, SaingomartContext dbContext, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_dbContext = dbContext;
			_mapper = mapper;
		}
		public async Task<List<UserAddress>> GetUserAddressesByUserIdAsync(string userId)
		{
			var userAddresses = await _dbContext.Useraddresses
				.Where(ua => ua.UserId == userId && ua.DeletedAt == null)
				.ToListAsync();
			return _mapper.Map<List<UserAddress>>(userAddresses);
		}
		public async Task<List<UserAddress>> GetUserAddressesAsync(string addressId)
		{
			var userAddresses = await _dbContext.Useraddresses
				.Where(ua => ua.Id == addressId && ua.DeletedAt == null)
				.ToListAsync();
			return _mapper.Map<List<UserAddress>>(userAddresses);
		}

		public async Task AddAddressAsync(UserAddress address)
		{
			var entity = _mapper.Map<Models.Useraddress>(address);

			// Nếu cần, bạn có thể gán lại CreatedAt ở đây:
			entity.CreatedAt = DateTime.UtcNow;

			_dbContext.Useraddresses.Add(entity);
			await _dbContext.SaveChangesAsync();
		}

		public async Task UpdateAddressAsync(UserAddress address)
		{
			var entity = await _dbContext.Useraddresses.FirstOrDefaultAsync(a => a.Id == address.Id && a.DeletedAt == null);
			if (entity == null) return;

			// Map các field từ domain object vào entity hiện có
			_mapper.Map(address, entity);  // AutoMapper sẽ gán các field trùng tên

			await _dbContext.SaveChangesAsync();
		}
		public async Task<bool> SoftDeleteAddressAsync(string addressId)
		{
			var entity = await _dbContext.Useraddresses.FirstOrDefaultAsync(a => a.Id == addressId && a.DeletedAt == null);
			if (entity == null) return false;

			entity.DeletedAt = DateTime.UtcNow;
			await _dbContext.SaveChangesAsync();
			return true;
		}

		public async Task SetDefaultAddressAsync(string userId, string addressId)
		{
			var addresses = await _dbContext.Useraddresses
				.Where(x => x.UserId == userId && x.DeletedAt == null)
				.ToListAsync();

			if (!addresses.Any()) return;

			foreach (var addr in addresses)
			{
				addr.IsDefault = addr.Id == addressId;
			}

			await _dbContext.SaveChangesAsync();
		}

	}
}
