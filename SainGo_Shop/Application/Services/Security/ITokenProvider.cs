
using Domain.Entities.Users;
using Domain.Modals.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Security
{
    public interface ITokenProvider
    {
        string CreateAccessToken(User user);
        UserToken CreateRefreshToken();
    }
}
