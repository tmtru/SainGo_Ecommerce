using Application.Repositories;
using AutoMapper;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Banner = Domain.Entities.Settings.Banner;

namespace Infrastructure.Repositories
{
	public class BannerRepository : IBannerRepository
	{
		private readonly SaingomartContext _context;
		private readonly IMapper _mapper;

		public BannerRepository(SaingomartContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<Banner> CreateAsync(Banner banner)
		{
			var entity = _mapper.Map<Infrastructure.Models.Banner>(banner);
			entity.Id = Guid.NewGuid().ToString();
			entity.CreatedAt = DateTime.UtcNow;

			_context.Banners.Add(entity);
			await _context.SaveChangesAsync();

			return _mapper.Map<Banner>(entity);
		}

		public async Task<Banner?> UpdateAsync(Banner banner)
		{
			var entity = await _context.Banners.FirstOrDefaultAsync(b => b.Id == banner.Id && b.DeletedAt == null);
			if (entity == null) return null;

			_mapper.Map(banner, entity);
			entity.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();
			return _mapper.Map<Banner>(entity);
		}

		public async Task<bool> DeleteAsync(string id)
		{
			var entity = await _context.Banners.FirstOrDefaultAsync(b => b.Id == id && b.DeletedAt == null);
			if (entity == null) return false;

			entity.DeletedAt = DateTime.UtcNow;
			await _context.SaveChangesAsync();

			return true;
		}

		public async Task<Banner?> GetByIdAsync(string id)
		{
			var entity = await _context.Banners
				.FirstOrDefaultAsync(b => b.Id == id && b.DeletedAt == null);

			return entity == null ? null : _mapper.Map<Banner>(entity);
		}

		public async Task<List<Banner>> GetAllAsync()
		{
			var entities = await _context.Banners
				.Where(b => b.DeletedAt == null)
				.OrderBy(b => b.DisplayOrder)
				.ToListAsync();

			return _mapper.Map<List<Banner>>(entities);
		}

		public async Task<List<Banner>> GetActiveBannersByPositionAsync(string position)
		{
			var now = DateTime.UtcNow;

			var entities = await _context.Banners
				.Where(b => b.DeletedAt == null
						 && b.IsActive == true
						 && b.Position == position
						 && b.StartDate <= now
						 && b.EndDate >= now)
				.OrderBy(b => b.DisplayOrder)
				.ToListAsync();

			return _mapper.Map<List<Banner>>(entities);
		}
	}
}
