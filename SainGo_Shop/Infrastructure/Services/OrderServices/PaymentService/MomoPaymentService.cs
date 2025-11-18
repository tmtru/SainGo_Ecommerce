using Application.Dtos.Common;
using Application.Services.OrderServices;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.OrderServices.PaymentService
{
	public class MomoPaymentService : IMomoPaymentService
	{
		private readonly HttpClient _httpClient;
		private readonly MomoOptions _options;

		public MomoPaymentService(HttpClient httpClient, IOptions<MomoOptions> options)
		{
			_httpClient = httpClient;
			_options = options.Value;
		}

		public async Task<MomoCreatePaymentResponse> CreatePaymentAsync(OrderInfoModel model)
		{
			model.OrderId = DateTime.UtcNow.Ticks.ToString();
			model.OrderInfo = $"Khách hàng: {model.FullName}. Nội dung: {model.OrderInfo}";
			long amountLong = (long)Math.Round(model.Amount, 0, MidpointRounding.AwayFromZero);

			var rawData =
				$"partnerCode={_options.PartnerCode}&accessKey={_options.AccessKey}" +
				$"&requestId={model.OrderId}&amount={amountLong}" +
				$"&orderId={model.OrderId}&orderInfo={model.OrderInfo}" +
				$"&returnUrl={_options.ReturnUrl}&notifyUrl={_options.NotifyUrl}&extraData=";


			var signature = ComputeHmacSha256(rawData, _options.SecretKey);

			var requestData = new
			{
				accessKey = _options.AccessKey,
				partnerCode = _options.PartnerCode,
				requestType = _options.RequestType,
				notifyUrl = _options.NotifyUrl,
				returnUrl = _options.ReturnUrl,
				orderId = model.OrderId,
				amount = amountLong.ToString(),

				orderInfo = model.OrderInfo,
				requestId = model.OrderId,
				extraData = "",
				signature = signature
			};

			var json = JsonConvert.SerializeObject(requestData);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			var response = await _httpClient.PostAsync(_options.MomoApiUrl, content);
			var responseString = await response.Content.ReadAsStringAsync();

			return JsonConvert.DeserializeObject<MomoCreatePaymentResponse>(responseString);
		}

		public MomoExecuteResponse HandleCallback(IQueryCollection query)
		{
			return new MomoExecuteResponse
			{
				Amount = query["amount"],
				OrderId = query["orderId"],
				OrderInfo = query["orderInfo"]
			};
		}

		private string ComputeHmacSha256(string message, string secretKey)
		{
			using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
			var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(message));
			return BitConverter.ToString(hash).Replace("-", "").ToLower();
		}
	}
}
