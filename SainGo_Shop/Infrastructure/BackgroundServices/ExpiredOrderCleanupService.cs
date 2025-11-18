using Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.BackgroundServices
{
	public class ExpiredOrderCleanupService : BackgroundService
	{
		private readonly IServiceProvider _serviceProvider;
		private readonly ILogger<ExpiredOrderCleanupService> _logger;

		private readonly TimeSpan _interval = TimeSpan.FromMinutes(5); // Mỗi 5 phút

		public ExpiredOrderCleanupService(IServiceProvider serviceProvider, ILogger<ExpiredOrderCleanupService> logger)
		{
			_serviceProvider = serviceProvider;
			_logger = logger;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					using var scope = _serviceProvider.CreateScope();
					var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

					var expiredBefore = DateTime.UtcNow.AddMinutes(-15);
					await orderService.RollbackExpiredUnpaidOrdersAsync(expiredBefore);

					_logger.LogInformation("✅ Đã rollback đơn hàng hết hạn trước {Time}", expiredBefore);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "❌ Lỗi khi xử lý đơn hàng hết hạn.");
				}

				await Task.Delay(_interval, stoppingToken);
			}
		}
	}
}
