using Domain.Modals.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Users
{
    public class UserToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? Token { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool IsRevoked { get; set; }

        public DateTime? CreatedAt { get; set; }

        public string? CreatedByIp { get; set; }

        public string UserId { get; set; } = null!;
    }
}
