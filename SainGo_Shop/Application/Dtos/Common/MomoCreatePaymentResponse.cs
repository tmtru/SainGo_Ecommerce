using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Common
{
	public class MomoCreatePaymentResponse
	{
		public string RequestId { get; set; }
		public int ErrorCode { get; set; }
		public string OrderId { get; set; }
		public string Message { get; set; }
		public string PayUrl { get; set; }
		public string Signature { get; set; }
	}
}
