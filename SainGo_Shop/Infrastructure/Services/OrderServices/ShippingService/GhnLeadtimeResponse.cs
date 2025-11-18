using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.OrderServices.ShippingService
{
	public class GhnLeadtimeResponse
	{
		public int code { get; set; }
		public string message { get; set; }
		public GhnLeadtimeData data { get; set; }
	}

	public class GhnLeadtimeData
	{
		public long leadtime { get; set; }
	}

}
