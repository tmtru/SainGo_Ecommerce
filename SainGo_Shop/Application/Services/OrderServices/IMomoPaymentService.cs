using Application.Dtos.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.OrderServices
{
	public interface IMomoPaymentService
	{
		Task<MomoCreatePaymentResponse> CreatePaymentAsync(OrderInfoModel model);
		MomoExecuteResponse HandleCallback(IQueryCollection query);
	}
}
