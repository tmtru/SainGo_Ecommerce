using Application.Dtos.Common;
using Application.Services.OrderServices;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.OrderServices.ShippingService
{
	public class GhnShippingProvider : IShippingProvider
	{
		private readonly HttpClient _httpClient;
		private readonly GhnConfig _config;

		public GhnShippingProvider(HttpClient httpClient, IOptions<GhnConfig> config)
		{
			_httpClient = httpClient;
			_config = config.Value;

			_httpClient.BaseAddress = new Uri(_config.BaseUrl);
			_httpClient.DefaultRequestHeaders.Add("Token", _config.Token);
			_httpClient.DefaultRequestHeaders.Add("ShopId", _config.ShopId);
		}

		public async Task<decimal> CalculateShippingFeeAsync(GhnCalculateShippingRequest request)
		{
			var body = new
			{
				from_district_id = 1454,
				from_ward_code = "21211",
				service_id = request.ServiceId,
				to_district_id = request.ToDistrictId,
				to_ward_code = request.ToWardCode,
				height = request.Height,
				length = request.Length,
				width = request.Width,
				weight = request.Weight,
				insurance_value = request.InsuranceValue,
				cod_failed_amount = request.CodFailedAmount ?? 0
			};

			var response = await _httpClient.PostAsJsonAsync("v2/shipping-order/fee", body);
			var content = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
			{
				Console.WriteLine("GHN ERROR: " + content); // Hoặc dùng logger
			}

			response.EnsureSuccessStatusCode();

			var result = await response.Content.ReadFromJsonAsync<GhnFeeResponse>();
			return result?.data?.total ?? 0;

		}
		public async Task<DateTime?> CalculateDeliveryTimeAsync(GhnCalculateShippingRequest request)
		{
			var body = new
			{
				from_district_id = 1454,
				from_ward_code = "21211",
				to_district_id = request.ToDistrictId,
				to_ward_code = request.ToWardCode,
				service_id = request.ServiceId
			};

			var response = await _httpClient.PostAsJsonAsync("v2/shipping-order/leadtime", body);
			var content = await response.Content.ReadAsStringAsync();

			if (!response.IsSuccessStatusCode)
			{
				Console.WriteLine("GHN LEADTIME ERROR: " + content);
				return null;
			}

			var result = await response.Content.ReadFromJsonAsync<GhnLeadtimeResponse>();
			if (result?.data?.leadtime != null)
			{
				var deliveryTime = DateTimeOffset.FromUnixTimeSeconds(result.data.leadtime).DateTime;
				return deliveryTime;
			}

			return null;
		}
		public async Task<List<GhnProvince>?> GetProvincesAsync()
		{
			var response = await _httpClient.GetAsync("master-data/province");
			if (!response.IsSuccessStatusCode) return null;

			var result = await response.Content.ReadFromJsonAsync<GhnProvinceResponse>();
			return result?.data;
		}
		public async Task<List<GhnDistrict>?> GetDistrictsAsync(int provinceId)
		{
			var response = await _httpClient.GetAsync($"master-data/district?province_id={provinceId}");
			if (!response.IsSuccessStatusCode) return null;

			var result = await response.Content.ReadFromJsonAsync<GhnDistrictResponse>();
			return result?.data;
		}
		public async Task<List<GhnWard>?> GetWardsAsync(int districtId)
		{
			var response = await _httpClient.GetAsync($"master-data/ward?district_id={districtId}");
			if (!response.IsSuccessStatusCode) return null;

			var result = await response.Content.ReadFromJsonAsync<GhnWardResponse>();
			return result?.data;
		}


	}

}
