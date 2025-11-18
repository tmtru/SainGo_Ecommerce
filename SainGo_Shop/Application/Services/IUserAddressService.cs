using Application.Dtos;
using Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public interface IUserAddressService
	{
		Task<List<UserAddress>> GetAddressesByUserIdAsync(string userId);
		Task<UserAddress?> GetDefaultAddressAsync(string userId);
		Task<UserAddress> GetAddressByIdAsync(string addressId);
		Task<UserAddress> AddAddressAsync(UserAddressDto address);
		Task<UserAddress> UpdateAddressAsync(UserAddressDto address);
		Task<bool> DeleteAddressAsync(string addressId);
		Task SetDefaultAddressAsync(string userId, string addressId);
	}
}
