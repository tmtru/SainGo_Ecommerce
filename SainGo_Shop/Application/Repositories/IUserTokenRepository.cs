using Domain.Entities.Users;
using Domain.Modals.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
    public interface IUserTokenRepository
    {
        Task AddAsync(UserToken token);
        Task<UserToken?> GetByTokenAsync(string token);
        Task RevokeTokenAsync(string token);
        Task<User?> GetUserByTokenAsync(string token);
    }

}
