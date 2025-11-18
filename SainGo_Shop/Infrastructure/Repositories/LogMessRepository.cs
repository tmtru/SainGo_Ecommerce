using Application.Repositories;
using Domain.Entities;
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
    public class LogMessRepository : ILogErrorRepository
    {
        private readonly SaingomartContext _context;
        public LogMessRepository(SaingomartContext context)
        {
            _context = context;
        }
        public async Task AddAsync(LogMess logMess)
        {
            await _context.Logerrors.AddAsync(new Logerror
            {
                Id = logMess.Id,
                CreateDate = logMess.CreateDate,
                LogContent = logMess.LogContent,
                StatusId = logMess.StatusId,
                ProcessContent = logMess.ProcessContent,
                TypeLog = logMess.TypeLog,
                CreateBy = logMess.CreateBy
            });
            await _context.SaveChangesAsync();
        }
    }
}
