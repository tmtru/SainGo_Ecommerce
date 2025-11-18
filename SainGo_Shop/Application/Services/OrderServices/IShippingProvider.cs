using Application.Dtos.Common;
using Infrastructure.Services.OrderServices.ShippingService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.OrderServices
{
	public interface IShippingProvider
	{
		Task<decimal> CalculateShippingFeeAsync(GhnCalculateShippingRequest ghn);
		Task<DateTime?> CalculateDeliveryTimeAsync(GhnCalculateShippingRequest request);
		Task<List<GhnDistrict>?> GetDistrictsAsync(int provinceId);
		Task<List<GhnWard>?> GetWardsAsync(int districtId);
		Task<List<GhnProvince>?> GetProvincesAsync();
	}
}
