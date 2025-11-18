using Domain.Entities.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories
{
	public interface ICouponRepository
	{
		// Coupon
		Task<Coupon> CreateCouponAsync(Coupon coupon);
		Task<Coupon?> UpdateCouponAsync(Coupon coupon);
		Task<bool> DeleteCouponAsync(string id);
		Task<Coupon?> GetByIdAsync(string id);
		Task<Coupon?> GetByCodeAsync(string code);

		// Applicability
		Task<List<CouponApplicability>> GetApplicabilitiesAsync(string couponId);
		Task AddApplicabilitiesAsync(List<CouponApplicability> list);
		Task DeleteApplicabilitiesByCouponIdAsync(string couponId);

		// UserCoupon
		Task<UserCoupon?> GetUserCouponAsync(string userId, string couponId);
		Task<UserCoupon> CreateOrUpdateUserCouponAsync(string userId, string couponId);

		//Admin
		Task<List<Coupon>> GetAllCouponsForAdminAsync();
	}

}
