using Application.Dtos;
using Domain.Entities.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public interface IBannerService
	{
		Task<Banner> CreateBannerAsync(CreateOrUpdateBannerDto dto);
		Task<Banner> UpdateBannerAsync(CreateOrUpdateBannerDto dto);
		Task<bool> DeleteBannerAsync(string id);
		Task<Banner?> GetByIdAsync(string id);
		Task<List<Banner>> GetAllAsync();
		Task<List<Banner>> GetActiveBannersByPositionAsync(string position);
	}
}
