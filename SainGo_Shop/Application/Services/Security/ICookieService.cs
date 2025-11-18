using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Security
{
    public interface ICookieService
    {
        void SetHttpOnlyCookie(string cookieName, string token, DateTime? expiration);
        void DeleteCookie(string cookieName);
    }
}
