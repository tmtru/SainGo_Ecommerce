using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Role
{
    public string RoleId { get; set; } = null!;

    public string? RoleName { get; set; }

    public string? Description { get; set; }

    public int? Type { get; set; }

    public ulong? IsDelete { get; set; }

    public string? CreateBy { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? CreateAt { get; set; }

    public DateTime? LastUpdate { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
