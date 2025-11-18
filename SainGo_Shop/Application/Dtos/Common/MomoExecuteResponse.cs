using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Common
{
	public class MomoExecuteResponse
	{
		public string PartnerCode { get; set; }
		public string OrderId { get; set; }
		public string RequestId { get; set; }
		public string Amount { get; set; }
		public string OrderInfo { get; set; }
		public string OrderType { get; set; }
		public string TransId { get; set; } // Mã giao dịch Momo
		public string Message { get; set; }
		public string LocalMessage { get; set; }
		public int ResultCode { get; set; } // 0 = success
		public string PayType { get; set; }
		public string ResponseTime { get; set; }
		public string ExtraData { get; set; }
		public string Signature { get; set; }
	}

}
