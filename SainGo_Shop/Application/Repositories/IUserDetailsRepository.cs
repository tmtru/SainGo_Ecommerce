using Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
	public interface IUserDetailsRepository
	{
		Task<List<UserAddress>> GetUserAddressesByUserIdAsync(string userId);
		Task AddAddressAsync(UserAddress address);
		Task UpdateAddressAsync(UserAddress address);
		Task<bool> SoftDeleteAddressAsync(string addressId);
		Task SetDefaultAddressAsync(string userId, string addressId);
		Task<List<UserAddress>> GetUserAddressesAsync(string addressId);

	}
}
