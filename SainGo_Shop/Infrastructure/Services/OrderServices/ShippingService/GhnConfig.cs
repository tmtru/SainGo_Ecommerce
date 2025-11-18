using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.OrderServices.ShippingService
{
	public class GhnConfig
	{
		public string Token { get; set; }
		public string ShopId { get; set; }
		public string BaseUrl { get; set; } = "https://online-gateway.ghn.vn/shiip/public-api/";
	}
}
