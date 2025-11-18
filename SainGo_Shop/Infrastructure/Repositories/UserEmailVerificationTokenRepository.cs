using Application.Repositories;
using AutoMapper;
using Domain.Entities.Users;
using Infrastructure.Data;
using Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
	public class UserEmailVerificationTokenRepository : IUserEmailVerificationTokenRepository
	{
		private readonly SaingomartContext _context;
		private readonly IMapper _mapper;

		public UserEmailVerificationTokenRepository(SaingomartContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task AddAsync(UserEmailToken token)
		{
			var entity = _mapper.Map<Useremailverificationtoken>(token);
			await _context.Useremailverificationtokens.AddAsync(entity);
		}

		public async Task<UserEmailToken?> GetByTokenAsync(string token)
		{
			var entity = await _context.Useremailverificationtokens
				.FirstOrDefaultAsync(t => t.Token == token && !t.IsUsed && t.ExpiryDate > DateTime.UtcNow);
			if (entity == null) return null;
			return _mapper.Map<UserEmailToken>(entity);
		}

		public async Task MarkAsUsedAsync(string token)
		{
			var found = await _context.Useremailverificationtokens.FirstOrDefaultAsync(t => t.Token == token);
			if (found != null)
			{
				found.IsUsed = true;
				_context.Useremailverificationtokens.Update(found);
			}
		}
		public async Task<DateTime?> GetLastSentTimeAsync(string userId)
		{
			var lastToken = await _context.Useremailverificationtokens
				.Where(t => t.UserId == userId)
				.OrderByDescending(t => t.CreatedDate)
				.FirstOrDefaultAsync();

			return lastToken?.CreatedDate;
		}

	}
}
