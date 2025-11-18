using Domain.Entities.Coupon.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Coupon
{
    public class CouponApplicability
    {
        public string Id { get; set; } = null!;
        public string CouponId { get; set; } = null!;
        public string ApplicableItemId { get; set; } = null!;
        public CouponItemType ItemType { get; set; }
        public DateTime? CreatedAt { get; set; }

        // Nếu muốn đơn giản hóa domain, KHÔNG cần navigation về Coupon
    }
}
