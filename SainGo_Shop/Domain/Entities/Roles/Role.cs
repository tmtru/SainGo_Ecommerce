using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Modals.Roles
{
    public class Role
    {
        public string RoleId { get;set; } = new Guid().ToString();
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }

        // Constructor để khởi tạo Role
        public Role(string roleId, string roleName, string description = "")
        {
            RoleId = roleId;
            RoleName = roleName;
            Description = description;
            IsDeleted = false; // Mặc định là chưa bị xóa
        }

        // Phương thức để cập nhật tên Role
        public void UpdateRoleName(string newRoleName)
        {
            RoleName = newRoleName;
        }

        // Phương thức để cập nhật mô tả Role
        public void UpdateDescription(string newDescription)
        {
            Description = newDescription;
        }

        // Phương thức để đánh dấu Role là bị xóa
        public void MarkAsDeleted()
        {
            IsDeleted = true;
        }

        // Phương thức để kiểm tra trạng thái của Role
        public bool IsActive()
        {
            return !IsDeleted;
        }
    }

}
