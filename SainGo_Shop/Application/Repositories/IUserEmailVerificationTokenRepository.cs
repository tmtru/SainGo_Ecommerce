using Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
    public interface IUserEmailVerificationTokenRepository
    {
		Task AddAsync(UserEmailToken token);
		Task<UserEmailToken?> GetByTokenAsync(string token);
		Task MarkAsUsedAsync(string token);

		Task<DateTime?> GetLastSentTimeAsync(string userId);
	}
}
