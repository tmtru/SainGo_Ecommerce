using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Usertoken
{
    public string Id { get; set; } = null!;

    public string? Token { get; set; }

    public DateTime? ExpiryDate { get; set; }

    public ulong? IsRevoked { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedByIp { get; set; }

    public string UserId { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
