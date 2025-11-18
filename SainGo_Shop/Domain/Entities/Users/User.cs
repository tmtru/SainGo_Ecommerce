using Domain.Entities.Users;
using Domain.Entities.Users.Enums;
using Domain.Modals.Roles;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modals.Users
{
    public class User
    {
        public string UserId { get; set; } = new Guid().ToString();
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public DateOnly? Dob { get; set; }
        public bool IsVerified { get; set; }
        public Role Role { get; set; }
        public string? RoleId { get; set; }
        public UserStatus IsDeleted { get; set; }
        public string? FullName { get; set; }

        public string? Phone { get; set; }

        public string? AvatarUrl { get; set; }

        public string? Gender { get; set; }

        public bool? PhoneVerified { get; set; }

        public DateTime? LastLogin { get; set; }
        public List<UserAddress> Useraddresses { get; set; } = new List<UserAddress>();
        public User() { }

        // Phương thức để xác minh tài khoản người dùng
        public void VerifyAccount()
        {
            IsVerified = true;
        }

        // Phương thức để cập nhật email
        public void UpdateEmail(string newEmail)
        {
            Email = newEmail;
        }

        // Phương thức để xóa người dùng
        public void DeleteAccount()
        {
            IsDeleted = UserStatus.Inactive;
        }

        // Phương thức để kiểm tra trạng thái tài khoản người dùng
        public bool IsActive()
        {
            return IsDeleted == UserStatus.Active || IsVerified;
        }
    }

}
