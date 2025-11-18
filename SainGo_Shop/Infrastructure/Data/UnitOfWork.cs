using Application.Common.UnitOfWork;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly SaingomartContext _dbContext;
		private IDbContextTransaction _transaction;

		public UnitOfWork(SaingomartContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			return await _dbContext.SaveChangesAsync(cancellationToken);
		}

		public async Task BeginTransactionAsync()
		{
			_transaction = await _dbContext.Database.BeginTransactionAsync();
		}

		public async Task CommitAsync()
		{
			await _transaction.CommitAsync();
		}

		public async Task RollbackAsync()
		{
			await _transaction.RollbackAsync();
		}
	}

}
