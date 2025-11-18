using Application.Common.CustomException;
using Application.Repositories;
using AutoMapper;
using Domain.Entities.Coupon;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
	public class CouponRepository : ICouponRepository
	{
		private readonly SaingomartContext _context;
		private readonly IMapper _mapper;

		public CouponRepository(SaingomartContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<List<Coupon>> GetAllCouponsForAdminAsync()
		{
			var coupons =  await _context.Coupons
				.Where(c => c.DeletedAt == null)
				.OrderByDescending(c => c.CreatedAt)
				.ToListAsync();
			return _mapper.Map<List<Coupon>>(coupons);
		}
		public async Task<Coupon> CreateCouponAsync(Coupon coupon)
		{
			bool isDuplicate = await _context.Coupons
				.AnyAsync(c => c.Code == coupon.Code && c.DeletedAt == null); 

			if (isDuplicate)
				throw new AppException($"Coupon code '{coupon.Code}' already exists.",400);

			var entity = _mapper.Map<Infrastructure.Models.Coupon>(coupon);
			entity.Id = Guid.NewGuid().ToString();
			entity.CreatedAt ??= DateTime.UtcNow;
			entity.ApplicableTo = "all_stores"; // Default value if not set
			_context.Coupons.Add(entity);
			await _context.SaveChangesAsync();

			return _mapper.Map<Coupon>(entity);
		}


		public async Task<Coupon?> UpdateCouponAsync(Coupon coupon)
		{
			var entity = await _context.Coupons.FirstOrDefaultAsync(c => c.Id == coupon.Id && c.DeletedAt == null);
			if (entity == null) return null;

			_mapper.Map(coupon, entity);
			entity.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();
			return _mapper.Map<Coupon>(entity);
		}

		public async Task<bool> DeleteCouponAsync(string id)
		{
			var entity = await _context.Coupons.FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
			if (entity == null) return false;

			entity.DeletedAt = DateTime.UtcNow;
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<Coupon?> GetByIdAsync(string id)
		{
			var entity = await _context.Coupons.FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
			return entity == null ? null : _mapper.Map<Coupon>(entity);
		}

		public async Task<Coupon?> GetByCodeAsync(string code)
		{
			var entity = await _context.Coupons.FirstOrDefaultAsync(c => c.Code == code && c.DeletedAt == null && c.IsActive == true);
			return entity == null ? null : _mapper.Map<Coupon>(entity);
		}


		public async Task<List<CouponApplicability>> GetApplicabilitiesAsync(string couponId)
		{
			var list = await _context.Couponapplicabilities
				.Where(a => a.CouponId == couponId)
				.ToListAsync();

			return _mapper.Map<List<CouponApplicability>>(list);
		}

		public async Task AddApplicabilitiesAsync(List<CouponApplicability> list)
		{
			var entities = _mapper.Map<List<Infrastructure.Models.Couponapplicability>>(list);
			foreach (var e in entities)
			{
				e.Id = Guid.NewGuid().ToString();
				e.CreatedAt = DateTime.UtcNow;
			}

			_context.Couponapplicabilities.AddRange(entities);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteApplicabilitiesByCouponIdAsync(string couponId)
		{
			var existing = await _context.Couponapplicabilities
				.Where(a => a.CouponId == couponId)
				.ToListAsync();

			_context.Couponapplicabilities.RemoveRange(existing);
			await _context.SaveChangesAsync();
		}


		public async Task<UserCoupon?> GetUserCouponAsync(string userId, string couponId)
		{
			var entity = await _context.Usercoupons
				.FirstOrDefaultAsync(x => x.UserId == userId && x.CouponId == couponId);

			return entity == null ? null : _mapper.Map<UserCoupon>(entity);
		}

		public async Task<UserCoupon> CreateOrUpdateUserCouponAsync(string userId, string couponId)
		{
			var entity = await _context.Usercoupons
				.FirstOrDefaultAsync(x => x.UserId == userId && x.CouponId == couponId);

			if (entity == null)
			{
				entity = new Infrastructure.Models.Usercoupon
				{
					Id = Guid.NewGuid().ToString(),
					UserId = userId,
					CouponId = couponId,
					UsageCount = 1,
					LastUsedAt = DateTime.UtcNow,
					CreatedAt = DateTime.UtcNow
				};
				_context.Usercoupons.Add(entity);
			}
			else
			{
				entity.UsageCount = (entity.UsageCount ?? 0) + 1;
				entity.LastUsedAt = DateTime.UtcNow;
				entity.UpdatedAt = DateTime.UtcNow;
			}

			await _context.SaveChangesAsync();
			return _mapper.Map<UserCoupon>(entity);
		}
	}

}
