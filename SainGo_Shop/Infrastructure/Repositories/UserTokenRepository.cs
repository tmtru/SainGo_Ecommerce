using Application.Repositories;
using Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserToken = Domain.Entities.Users.UserToken;
using User = Domain.Modals.Users.User;
using DbUserToken = Infrastructure.Models.Usertoken;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Users.Enums;
using AutoMapper;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class UserTokenRepository : IUserTokenRepository
    {
        private readonly SaingomartContext _context;
        private IMapper _mapper;

        public UserTokenRepository(SaingomartContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(UserToken token)
        {
            if (token == null)
                throw new ArgumentNullException(nameof(token), "Token cannot be null");

            var dbToken = _mapper.Map<DbUserToken>(token);

            await _context.Usertokens.AddAsync(dbToken);
            await _context.SaveChangesAsync();
        }

        public async Task<UserToken?> GetByTokenAsync(string token)
        {
            var dbToken = await _context.Usertokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == token && t.IsRevoked != 1);

            if (dbToken == null)
                return null;

            return _mapper.Map<UserToken>(dbToken);
        }

        public async Task RevokeTokenAsync(string token)
        {
            var existingToken = await _context.Usertokens.FirstOrDefaultAsync(t => t.Token == token);
            if (existingToken != null)
            {
                existingToken.IsRevoked = 1;
                _context.Usertokens.Update(existingToken);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<User?> GetUserByTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("Token must not be empty.", nameof(token));
            }

            var dbuserToken = await _context.Usertokens
                .Include(t => t.User)
                .ThenInclude(u => u.Role)
				.FirstOrDefaultAsync(t => t.Token == token && t.IsRevoked == 0);

            if (dbuserToken == null)
            {
                return null;
            }
            var user = _mapper.Map<User>(dbuserToken.User);
            return user;
        }
    }
}
