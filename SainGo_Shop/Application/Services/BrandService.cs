using Application.Dtos;
using Application.Repositories;
using Domain.Entities.Information;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class BrandService : IBrandService
	{
		private readonly IBrandRepository _brandRepository;

		public BrandService(IBrandRepository brandRepository)
		{
			_brandRepository = brandRepository;
		}

		public async Task<IEnumerable<Brand>> GetAllAsync()
		{
			return await _brandRepository.GetAllAsync();
		}

		public async Task<Brand?> GetByIdAsync(string id)
		{
			return await _brandRepository.GetByIdAsync(id);
		}

		public async Task<Brand> CreateAsync(BrandCreateDto dto)
		{
			var brand = new Brand
			{
				Id = Guid.NewGuid().ToString(),
				Name = dto.Name,
				Slug = dto.Slug,
				Description = dto.Description,
				LogoUrl = dto.LogoUrl,
				Website = dto.Website,
				ContactInfo = dto.ContactInfo,
				IsActive = dto.IsActive ?? true,
				CreatedAt = DateTime.UtcNow,
				DeletedAt = null
			};

			return await _brandRepository.CreateAsync(brand);
		}

		public async Task<Brand?> UpdateAsync(Brand brand)
		{
			return await _brandRepository.UpdateAsync(brand);
		}

		public async Task<bool> DeleteAsync(string id)
		{
			return await _brandRepository.DeleteAsync(id);
		}
	}
}
