using Application.Dtos.Common;
using Application.Services.OrderServices;
using Infrastructure.Services.OrderServices.ShippingService;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ShippingController : ControllerBase
	{
		private readonly IShippingProvider _shippingProvider;

		public ShippingController(IShippingProvider shippingProvider)
		{
			_shippingProvider = shippingProvider;
		}

		[HttpPost("calculate-fee")]
		public async Task<IActionResult> CalculateFee([FromBody] GhnCalculateShippingRequest request)
		{
			if (request == null)
				return Ok(new ApiResponse<string>(false, "Yêu cầu không hợp lệ", null, 400));

			var fee = await _shippingProvider.CalculateShippingFeeAsync(request);
			return Ok(new ApiResponse<decimal>(true, "Tính phí thành công", fee, 200));
		}

		[HttpPost("calculate-leadtime")]
		public async Task<IActionResult> CalculateLeadTime([FromBody] GhnCalculateShippingRequest request)
		{
			if (request == null)
				return Ok(new ApiResponse<string>(false, "Yêu cầu không hợp lệ", null, 400));

			var deliveryDate = await _shippingProvider.CalculateDeliveryTimeAsync(request);
			return Ok(new ApiResponse<DateTime?>(true, "Tính ngày giao hàng thành công", deliveryDate, 200));
		}
	}
}
