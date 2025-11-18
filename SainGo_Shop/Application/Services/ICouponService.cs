using Application.Dtos;
using Domain.Entities.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public interface ICouponService
	{
		Task<Coupon> CreateCouponAsync(CouponDto coupon);
		Task<Coupon?> UpdateCouponAsync(CouponDto coupon);
		Task<bool> DeleteCouponAsync(string id);
		Task<Coupon?> GetByIdAsync(string id);

		Task<List<Coupon>> GetAllCouponsForAdminAsync();
		Task<Coupon?> GetByCodeAsync(string code);
		Task<decimal> ApplyCouponAsync(string code, decimal orderAmount, string? userId = null);
		Task<decimal> CheckCouponAsync(string code, decimal orderAmount, string? userId = null);
	}
}
