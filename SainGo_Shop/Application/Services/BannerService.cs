using Application.Common.CustomException;
using Application.Dtos;
using Application.Repositories;
using Domain.Entities.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class BannerService : IBannerService
	{
		private readonly IBannerRepository _bannerRepository;

		public BannerService(IBannerRepository bannerRepository)
		{
			_bannerRepository = bannerRepository;
		}

		public async Task<Banner> CreateBannerAsync(CreateOrUpdateBannerDto dto)
		{
			if (dto.StartDate >= dto.EndDate)
				throw new AppException("Ngày bắt đầu phải nhỏ hơn ngày kết thúc", 400);

			var banner = new Banner
			{
				Title = dto.Title,
				ImageUrl = dto.ImageUrl,
				LinkUrl = dto.LinkUrl,
				Position = dto.Position,
				DisplayOrder = dto.DisplayOrder,
				StartDate = dto.StartDate,
				EndDate = dto.EndDate,
				IsActive = dto.IsActive ?? true
			};

			return await _bannerRepository.CreateAsync(banner);
		}

		public async Task<Banner> UpdateBannerAsync(CreateOrUpdateBannerDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Id))
				throw new AppException("ID không được để trống", 400);

			var existing = await _bannerRepository.GetByIdAsync(dto.Id);
			if (existing == null)
				throw new AppException("Không tìm thấy banner", 404);

			// Validate ngày
			if (dto.StartDate >= dto.EndDate)
				throw new AppException("Ngày bắt đầu phải nhỏ hơn ngày kết thúc", 400);

			existing.Title = dto.Title;
			existing.ImageUrl = dto.ImageUrl;
			existing.LinkUrl = dto.LinkUrl;
			existing.Position = dto.Position;
			existing.DisplayOrder = dto.DisplayOrder;
			existing.StartDate = dto.StartDate;
			existing.EndDate = dto.EndDate;
			existing.IsActive = dto.IsActive ?? true;

			var updated = await _bannerRepository.UpdateAsync(existing);
			if (updated == null)
				throw new AppException("Cập nhật banner thất bại", 500);

			return updated;
		}

		public async Task<bool> DeleteBannerAsync(string id)
		{
			var success = await _bannerRepository.DeleteAsync(id);
			if (!success)
				throw new AppException("Không tìm thấy banner để xoá", 404);

			return true;
		}

		public async Task<Banner?> GetByIdAsync(string id)
		{
			return await _bannerRepository.GetByIdAsync(id);
		}

		public async Task<List<Banner>> GetAllAsync()
		{
			return await _bannerRepository.GetAllAsync();
		}

		public async Task<List<Banner>> GetActiveBannersByPositionAsync(string position)
		{
			return await _bannerRepository.GetActiveBannersByPositionAsync(position);
		}
	}
}
