using Application.Repositories;
using AutoMapper;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Brand = Domain.Entities.Information.Brand;

namespace Infrastructure.Repositories
{
	public class BrandRepository : IBrandRepository
	{
		private readonly SaingomartContext _context;
		private readonly IMapper _mapper;

		public BrandRepository(SaingomartContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<IEnumerable<Brand>> GetAllAsync()
		{
			var entities = await _context.Brands
				.AsNoTracking()
				.Where(b => b.DeletedAt == null)
				.ToListAsync();

			return _mapper.Map<IEnumerable<Brand>>(entities);
		}

		public async Task<Brand?> GetByIdAsync(string id)
		{
			var entity = await _context.Brands
				.AsNoTracking()
				.FirstOrDefaultAsync(b => b.Id == id && b.DeletedAt == null);

			return entity == null ? null : _mapper.Map<Brand>(entity);
		}

		public async Task<Brand> CreateAsync(Brand brand)
		{
			brand.Id = Guid.NewGuid().ToString();
			brand.CreatedAt = DateTime.UtcNow;

			var entity = _mapper.Map<Infrastructure.Models.Brand>(brand);
			_context.Brands.Add(entity);

			await _context.SaveChangesAsync();
			return _mapper.Map<Brand>(entity);
		}

		public async Task<Brand?> UpdateAsync(Brand brand)
		{
			var entity = await _context.Brands
				.FirstOrDefaultAsync(b => b.Id == brand.Id && b.DeletedAt == null);

			if (entity == null)
				return null;

			_mapper.Map(brand, entity);

			await _context.SaveChangesAsync();
			return _mapper.Map<Brand>(entity);
		}

		public async Task<bool> DeleteAsync(string id)
		{
			var entity = await _context.Brands
				.FirstOrDefaultAsync(b => b.Id == id && b.DeletedAt == null);

			if (entity == null)
				return false;

			entity.DeletedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();
			return true;
		}
	}
}
