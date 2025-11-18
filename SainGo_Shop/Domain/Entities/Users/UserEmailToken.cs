using Domain.Modals.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Users
{
    public class UserEmailToken
    {
		public Guid Id { get; set; } = Guid.NewGuid();

		public string UserId { get; set; } = null!;

		public string Token { get; set; } = null!;

		public DateTime ExpiryDate { get; set; }

		public bool IsUsed { get; set; }

		public DateTime? CreatedDate { get; set; }

		public virtual User User { get; set; } = null!;
	}
}
