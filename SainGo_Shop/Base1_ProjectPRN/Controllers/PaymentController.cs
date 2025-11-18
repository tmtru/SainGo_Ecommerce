using Application.Dtos.Common;
using Application.Services.OrderServices;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace SainGoMart.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PaymentController : ControllerBase
	{
		private readonly IMomoPaymentService _momoService;
		private readonly IOrderService _orderService;

		public PaymentController(IMomoPaymentService momoService, IOrderService orderService)
		{
			_momoService = momoService;
			_orderService = orderService;
		}

		[HttpPost("momo/create")]
		public async Task<IActionResult> CreateMomoPayment([FromQuery] string orderId)
		{
			var order = await _orderService.GetByIdAsync(orderId);
			if (order == null)
				return Ok(new ApiResponse<object>(false, "Không tìm thấy đơn hàng", null, 404));

			var model = new OrderInfoModel
			{
				OrderId = order.Id,
				FullName = order.CustomerId ?? "Khách hàng",
				Amount = order.TotalAmount,
				OrderInfo = $"Thanh toán đơn hàng #{order.Id}"
			};

			var result = await _momoService.CreatePaymentAsync(model);

			if (result.ErrorCode == 0)
				return Ok(new ApiResponse<object>(true, "Tạo thanh toán Momo thành công", result.PayUrl, 200));
			else
				return Ok(new ApiResponse<object>(false, $"Lỗi Momo: {result.Message}", null, 400));
		}

		[HttpGet("momo-callback")]
		public async Task<IActionResult> HandleCallback()
		{
			var response = _momoService.HandleCallback(Request.Query);

            //if (response.ResultCode == 0)
            //{
            //	await _orderService.ConfirmOrderPaymentAsync(response.OrderId);
            //	return Redirect($"/account");
            //}

            var redirectUrl = $"http://localhost:3000/";
            return Redirect(redirectUrl);
        }

		[HttpPost("momo-notify")]
		public async Task<IActionResult> Notify()
		{
			var response = _momoService.HandleCallback(Request.Query);

			if (response.ResultCode == 0)
			{
				await _orderService.ConfirmOrderPaymentAsync(response.OrderId);
				return Ok(new { status = "success" });
			}

			return Ok(new { status = "fail", message = response.LocalMessage });
		}
	}
}
