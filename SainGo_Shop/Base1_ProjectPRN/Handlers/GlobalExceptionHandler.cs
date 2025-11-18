using Application.Common.CustomException;
using Application.Dtos;
using Application.Dtos.Common;
using Application.Repositories;
using Domain.Entities;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace Base1_ProjectPRN.Handlers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GlobalExceptionHandler> _logger;


        public GlobalExceptionHandler(IServiceScopeFactory scopeFactory, ILogger<GlobalExceptionHandler> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var _logRepository = scope.ServiceProvider.GetRequiredService<ILogErrorRepository>();
            var (realStatusCode, userMessage, logMessage) = GetErrorResponse(exception);

            // Ghi log ra console/file
            _logger.LogError(exception, "Unhandled exception: {Message}", logMessage);

            // Ghi log vào DB
            await _logRepository.AddAsync(new LogMess
            {
                Id = Guid.NewGuid().ToString(),
                CreateDate = DateTime.UtcNow,
                LogContent = exception.ToString(),
                StatusId = (int)realStatusCode,
                ProcessContent = "Unhandled in middleware",
                TypeLog = 1,
                CreateBy = "System"
            });
            _logger.LogInformation("Hell");
            httpContext.Response.Clear();

            // Trả lỗi cho client với HTTP 200, nhưng StatusCode nằm trong response body
            httpContext.Response.StatusCode = StatusCodes.Status200OK;
            httpContext.Response.ContentType = "application/json";
            var response = new ApiResponse<object>(false, userMessage, null, (int)realStatusCode);
            await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }

        private (HttpStatusCode statusCode, string userMessage, string logMessage) GetErrorResponse(Exception exception)
        {
            if (exception is AppException appEx)
            {
                return ((HttpStatusCode)appEx.StatusCode, appEx.Message, appEx.Message);
            }
            if (exception is UnauthorizedAccessException)
            {
                _logger.LogWarning("Unauthorized access attempt: {Message}", exception.Message);
                return (HttpStatusCode.OK, "Unauthorized access", exception.Message);
            }
            return (HttpStatusCode.OK, "", exception.Message);
        }

    }
}
