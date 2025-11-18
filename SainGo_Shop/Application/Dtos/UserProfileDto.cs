using Domain.Entities.Users.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class UserProfileDto
    {
        public string UserId { get; set; } = null!;
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Gender { get; set; }
        public DateOnly? Dob { get; set; }
        public bool IsVerified { get; set; }
        public string RoleName { get; set; } = "user";
        public bool isActive {  get; set; }
    }
}
