using Application.Common.CustomException;
using Application.Dtos;
using Application.Repositories;
using Application.Repository;
using Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class UserAddressService : IUserAddressService
	{
		private readonly IUserDetailsRepository _userDetailsRepository;

		public UserAddressService(IUserDetailsRepository userDetailsRepository)
		{
			_userDetailsRepository = userDetailsRepository;
		}

		public async Task<List<UserAddress>> GetAddressesByUserIdAsync(string userId)
		{
			return await _userDetailsRepository.GetUserAddressesByUserIdAsync(userId);
		}

		public async Task<UserAddress?> GetDefaultAddressAsync(string userId)
		{
			var list = await _userDetailsRepository.GetUserAddressesByUserIdAsync(userId);
			return list.FirstOrDefault(x => x.IsDefault == true);
		}

		public async Task<UserAddress> GetAddressByIdAsync(string addressId)
		{
			var list = await _userDetailsRepository.GetUserAddressesAsync(addressId);
			var found = list.FirstOrDefault(x => x.Id == addressId);
			if (found == null)
				throw new AppException("Không tìm thấy địa chỉ", 404);

			return found;
		}

		public async Task<UserAddress> AddAddressAsync(UserAddressDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.UserId))
				throw new AppException("UserId không được để trống", 400);

			if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.FullAddress))
				throw new AppException("Tên và địa chỉ không được để trống", 400);

			var address = new UserAddress
			{
				Id = Guid.NewGuid().ToString(),
				UserId = dto.UserId,
				Name = dto.Name,
				FullAddress = dto.FullAddress,
				Ward = dto.Ward,
				District = dto.District,
				City = dto.City,
				Latitude = dto.Latitude,
				Longitude = dto.Longitude,
				IsDefault = dto.IsDefault ?? false,
				CreatedAt = DateTime.UtcNow
			};

			await _userDetailsRepository.AddAddressAsync(address);

			return address;
		}

		public async Task<UserAddress> UpdateAddressAsync(UserAddressDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Id))
				throw new AppException("ID địa chỉ không được để trống", 400);

			var addresses = await _userDetailsRepository.GetUserAddressesAsync(dto.UserId);
			var existing = addresses.FirstOrDefault(x => x.Id == dto.Id && x.DeletedAt == null);

			if (existing == null)
				throw new AppException("Không tìm thấy địa chỉ để cập nhật", 404);

			// Map thủ công các trường có thể cập nhật
			existing.Name = dto.Name;
			existing.FullAddress = dto.FullAddress;
			existing.Ward = dto.Ward;
			existing.District = dto.District;
			existing.City = dto.City;
			existing.Latitude = dto.Latitude;
			existing.Longitude = dto.Longitude;
			existing.IsDefault = dto.IsDefault;

			await _userDetailsRepository.UpdateAddressAsync(existing);

			return existing;
		}

		public async Task<bool> DeleteAddressAsync(string addressId)
		{
			if (string.IsNullOrWhiteSpace(addressId))
				throw new AppException("ID địa chỉ không được để trống", 400);

			var result = await _userDetailsRepository.SoftDeleteAddressAsync(addressId);
			if (!result)
				throw new AppException("Không tìm thấy địa chỉ để xoá", 404);

			return result;
		}

		public async Task SetDefaultAddressAsync(string userId, string addressId)
		{
			var addresses = await _userDetailsRepository.GetUserAddressesByUserIdAsync(userId);
			if (!addresses.Any(x => x.Id == addressId))
				throw new AppException("Không tìm thấy địa chỉ để đặt mặc định.", 404);

			await _userDetailsRepository.SetDefaultAddressAsync(userId, addressId);
		}


	}
}
