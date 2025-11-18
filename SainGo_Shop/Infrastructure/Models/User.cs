using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class User
{
    public string UserId { get; set; } = null!;

    public string? PasswordHash { get; set; }

    public string? PasswordSalt { get; set; }

    public string? Email { get; set; }

    public string? UserName { get; set; }

    public DateOnly? Dob { get; set; }

    public ulong? IsVerified { get; set; }

    public ulong? IsDeleted { get; set; }

    public string? UpdateBy { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? LastUpdate { get; set; }

    public string? RoleId { get; set; }

    public string? FullName { get; set; }

    public string? Phone { get; set; }

    public string? AvatarUrl { get; set; }

    public string? Gender { get; set; }

    public bool? PhoneVerified { get; set; }

    public DateTime? LastLogin { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual ICollection<Notificationpreference> Notificationpreferences { get; set; } = new List<Notificationpreference>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Productreview> Productreviews { get; set; } = new List<Productreview>();

    public virtual Role? Role { get; set; }

    public virtual ICollection<Storereview> Storereviews { get; set; } = new List<Storereview>();

    public virtual ICollection<Store> Stores { get; set; } = new List<Store>();

    public virtual ICollection<Useraddress> Useraddresses { get; set; } = new List<Useraddress>();

    public virtual ICollection<Usercoupon> Usercoupons { get; set; } = new List<Usercoupon>();

    public virtual ICollection<Useremailverificationtoken> Useremailverificationtokens { get; set; } = new List<Useremailverificationtoken>();

    public virtual ICollection<Usertoken> Usertokens { get; set; } = new List<Usertoken>();
}
