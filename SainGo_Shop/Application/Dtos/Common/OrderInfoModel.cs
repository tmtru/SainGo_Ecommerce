using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Common
{
	public class OrderInfoModel
	{
		public string FullName { get; set; } = string.Empty;
		public decimal Amount { get; set; }
		public string OrderInfo { get; set; } = string.Empty;
		public string OrderId { get; set; } = string.Empty;
	}
}
