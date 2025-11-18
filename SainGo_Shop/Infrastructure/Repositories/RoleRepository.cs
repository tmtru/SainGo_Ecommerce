using Application.Repository;
using AutoMapper;
using Domain.Modals.Roles;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly SaingomartContext _saingomartContext;
        private readonly IMapper _mapper;

        public RoleRepository(SaingomartContext saingomartContext,  IMapper mapper)
        {
            _saingomartContext = saingomartContext;
            _mapper = mapper;
        }
        public Task AddAsync(Role role)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(string roleId)
        {
            throw new NotImplementedException();
        }

        public Task<List<Role>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<Role?> GetByIdAsync(string roleId)
        {
            var role = await _saingomartContext.Roles.FirstOrDefaultAsync( r => r.RoleId == roleId);
            return _mapper.Map<Role>(role);
        }

        public async Task<Role?> GetByNameAsync(string name)
        {
            var role = await _saingomartContext.Roles.FirstOrDefaultAsync( r => r.RoleName == name);
            return _mapper.Map<Role>(role);
        }

        public Task UpdateAsync(Role role)
        {
            throw new NotImplementedException();
        }
    }
}
