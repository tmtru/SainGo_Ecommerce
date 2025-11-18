using Domain.Entities.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
	public interface IBannerRepository
	{
		Task<Banner> CreateAsync(Banner banner);
		Task<Banner?> UpdateAsync(Banner banner);
		Task<bool> DeleteAsync(string id);
		Task<Banner?> GetByIdAsync(string id);
		Task<List<Banner>> GetAllAsync();
		Task<List<Banner>> GetActiveBannersByPositionAsync(string position);
	}
}
