using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Users.Enums
{
    public enum UserStatus : ulong
    {
        Active = 1,  // Người dùng hoạt động
        Inactive = 0,  // Người dùng không hoạt động
    }

}
