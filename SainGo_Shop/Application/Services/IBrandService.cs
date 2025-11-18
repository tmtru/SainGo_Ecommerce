using Application.Dtos;
using Domain.Entities.Information;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public interface IBrandService
	{
		Task<IEnumerable<Brand>> GetAllAsync();
		Task<Brand?> GetByIdAsync(string id);
		Task<Brand> CreateAsync(BrandCreateDto dto);
		Task<Brand?> UpdateAsync(Brand brand);
		Task<bool> DeleteAsync(string id);
	}
}
