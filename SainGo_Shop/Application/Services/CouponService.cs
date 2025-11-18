using Application.Common.CustomException;
using Application.Repositories;
using Domain.Entities.Coupon.Enums;
using Domain.Entities.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;

namespace Application.Services
{
	public class CouponService : ICouponService
	{
		private readonly ICouponRepository _couponRepository;

		public CouponService(ICouponRepository couponRepository)
		{
			_couponRepository = couponRepository;
		}

		public async Task<Coupon> CreateCouponAsync(CouponDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Code))
				throw new AppException("Mã giảm giá không được để trống.", 400);

			var coupon = new Coupon
			{
				Id = Guid.NewGuid().ToString(),
				Code = dto.Code.Trim().ToUpper(),
				Name = dto.Name,
				Description = dto.Description,
				Type = dto.Type,
				Value = dto.Value,
				MinOrderAmount = dto.MinOrderAmount,
				MaxDiscountAmount = dto.MaxDiscountAmount,
				UsageLimit = dto.UsageLimit,
				PerUserLimit = dto.PerUserLimit,
				ApplicableTo = dto.ApplicableTo,
				StartDate = dto.StartDate,
				EndDate = dto.EndDate,
				IsActive = dto.IsActive,
				CreatedAt = DateTime.UtcNow
			};

			return await _couponRepository.CreateCouponAsync(coupon);
		}

		public async Task<Coupon?> UpdateCouponAsync(CouponDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Id))
				throw new AppException("ID mã giảm giá không hợp lệ.", 400);

			var existing = await _couponRepository.GetByIdAsync(dto.Id);
			if (existing == null)
				throw new AppException("Không tìm thấy mã giảm giá để cập nhật.", 404);

			existing.Name = dto.Name;
			existing.Description = dto.Description;
			existing.Type = dto.Type;
			existing.Value = dto.Value;
			existing.MinOrderAmount = dto.MinOrderAmount;
			existing.MaxDiscountAmount = dto.MaxDiscountAmount;
			existing.UsageLimit = dto.UsageLimit;
			existing.PerUserLimit = dto.PerUserLimit;
			existing.ApplicableTo = dto.ApplicableTo;
			existing.StartDate = dto.StartDate;
			existing.EndDate = dto.EndDate;
			existing.IsActive = dto.IsActive;
			existing.UpdatedAt = DateTime.UtcNow;

			return await _couponRepository.UpdateCouponAsync(existing);
		}


		public async Task<bool> DeleteCouponAsync(string id)
		{
			if (string.IsNullOrWhiteSpace(id))
				throw new AppException("ID mã giảm giá không hợp lệ.", 400);

			return await _couponRepository.DeleteCouponAsync(id);
		}

		public async Task<Coupon?> GetByIdAsync(string id)
		{
			return await _couponRepository.GetByIdAsync(id);
		}

		public async Task<Coupon?> GetByCodeAsync(string code)
		{
			return await _couponRepository.GetByCodeAsync(code.ToUpper());
		}

		/// <summary>
		/// Áp mã giảm giá, trả về số tiền được giảm
		/// </summary>
		public async Task<decimal> ApplyCouponAsync(string code, decimal orderAmount, string? userId = null)
		{
			var coupon = await _couponRepository.GetByCodeAsync(code.ToUpper());

			if (coupon == null || !coupon.IsActive || coupon.DeletedAt != null)
				throw new AppException("Mã giảm giá không tồn tại hoặc không còn hiệu lực.", 400);

			if (DateTime.UtcNow < coupon.StartDate || DateTime.UtcNow > coupon.EndDate)
				throw new AppException("Mã giảm giá đã hết hạn.", 400);

			if (coupon.MinOrderAmount.HasValue && orderAmount < coupon.MinOrderAmount.Value)
				throw new AppException($"Đơn hàng phải tối thiểu {coupon.MinOrderAmount.Value:N0} để sử dụng mã này.", 400);

			// Kiểm tra giới hạn người dùng
			if (!string.IsNullOrEmpty(userId) && coupon.PerUserLimit.HasValue)
			{
				var userCoupon = await _couponRepository.GetUserCouponAsync(userId, coupon.Id);
				if (userCoupon != null && userCoupon.UsageCount >= coupon.PerUserLimit)
					throw new AppException("Bạn đã sử dụng hết số lần cho phép của mã giảm giá này.", 400);
			}

			// Tính giảm giá
			decimal discount = 0;
			if (coupon.Type == CouponType.Percentage)
			{
				discount = orderAmount * (coupon.Value / 100);
				if (coupon.MaxDiscountAmount.HasValue)
					discount = Math.Min(discount, coupon.MaxDiscountAmount.Value);
			}
			else if (coupon.Type == CouponType.FixedAmount)
			{
				discount = coupon.Value;
			}
			await _couponRepository.CreateOrUpdateUserCouponAsync(userId, coupon.Id);
			return discount;
		}
		public async Task<decimal> CheckCouponAsync(string code, decimal orderAmount, string? userId = null)
		{
			var coupon = await _couponRepository.GetByCodeAsync(code.ToUpper());

			if (coupon == null || !coupon.IsActive || coupon.DeletedAt != null)
				throw new AppException("Mã giảm giá không tồn tại hoặc không còn hiệu lực.", 400);

			if (DateTime.UtcNow < coupon.StartDate || DateTime.UtcNow > coupon.EndDate)
				throw new AppException("Mã giảm giá đã hết hạn.", 400);

			if (coupon.MinOrderAmount.HasValue && orderAmount < coupon.MinOrderAmount.Value)
				throw new AppException($"Đơn hàng phải tối thiểu {coupon.MinOrderAmount.Value:N0} để sử dụng mã này.", 400);

			// Kiểm tra giới hạn người dùng
			if (!string.IsNullOrEmpty(userId) && coupon.PerUserLimit.HasValue)
			{
				var userCoupon = await _couponRepository.GetUserCouponAsync(userId, coupon.Id);
				if (userCoupon != null && userCoupon.UsageCount >= coupon.PerUserLimit)
					throw new AppException("Bạn đã sử dụng hết số lần cho phép của mã giảm giá này.", 400);
			}

			// Tính giảm giá
			decimal discount = 0;
			if (coupon.Type == CouponType.Percentage)
			{
				discount = orderAmount * (coupon.Value / 100);
				if (coupon.MaxDiscountAmount.HasValue)
					discount = Math.Min(discount, coupon.MaxDiscountAmount.Value);
			}
			else if (coupon.Type == CouponType.FixedAmount)
			{
				discount = coupon.Value;
			}

			return discount;
		}

		public Task<List<Coupon>> GetAllCouponsForAdminAsync()
		{
			return _couponRepository.GetAllCouponsForAdminAsync();


		}
	}
}
