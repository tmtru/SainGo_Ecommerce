using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.OrderServices.ShippingService
{
	public class GhnCalculateShippingRequest
	{
		public int ToDistrictId { get; set; }
		public string ToWardCode { get; set; }
		public int ServiceId { get; set; }

		public int? Length { get; set; } = 20;
		public int? Width { get; set; } = 20;
		public int? Height { get; set; } = 20;
		public int? Weight { get; set; } = 500;

		public int? InsuranceValue { get; set; } = 0;
		public int? CodFailedAmount { get; set; }
	}
}
