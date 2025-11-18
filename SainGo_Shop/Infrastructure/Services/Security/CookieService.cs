using Application.Services.Security;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Security
{
    public class CookieService : ICookieService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CookieService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void SetHttpOnlyCookie(string cookieName, string token, DateTime? expiration)
        {
            if (_httpContextAccessor.HttpContext == null)
            {
                throw new InvalidOperationException("HttpContext is not available. This service can only be used in an HTTP request context.");
            }

            _httpContextAccessor.HttpContext.Response.Cookies.Append(
                cookieName,
                token,
                new CookieOptions
                {
                    HttpOnly = true,        // Không thể truy cập bằng JavaScript
                    Expires = expiration,   // Thời gian hết hạn của cookie
                    IsEssential = true,     // Đánh dấu là cookie thiết yếu
                    Secure = true,          // Chỉ gửi qua HTTPS
                    SameSite = SameSiteMode.Strict // Bảo vệ CSRF
                }
            );
        }

        public void DeleteCookie(string cookieName)
        {
            if (_httpContextAccessor.HttpContext == null)
            {
                throw new InvalidOperationException("HttpContext is not available. This service can only be used in an HTTP request context.");
            }

            _httpContextAccessor.HttpContext.Response.Cookies.Delete(cookieName);
        }
    }
}
