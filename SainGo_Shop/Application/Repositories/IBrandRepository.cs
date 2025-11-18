using Domain.Entities.Cart;
using Domain.Entities.Information;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
	public interface IBrandRepository
	{
		Task<IEnumerable<Brand>> GetAllAsync();
		Task<Brand?> GetByIdAsync(string id);
		Task<Brand> CreateAsync(Brand brand);
		Task<Brand?> UpdateAsync(Brand brand);
		Task<bool> DeleteAsync(string id);
	}
}
