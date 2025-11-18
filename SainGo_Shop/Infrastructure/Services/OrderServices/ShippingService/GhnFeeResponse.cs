using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.OrderServices.ShippingService
{
	public class GhnFeeResponse
	{
		public int code { get; set; }
		public string message { get; set; }
		public GhnFeeData data { get; set; }
	}

	public class GhnFeeData
	{
		public decimal total { get; set; }
		public decimal service_fee { get; set; }
		public decimal insurance_fee { get; set; }
	}


}
