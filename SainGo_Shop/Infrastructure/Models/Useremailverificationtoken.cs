using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Useremailverificationtoken
{
    public Guid Id { get; set; }

    public string UserId { get; set; } = null!;

    public string Token { get; set; } = null!;

    public DateTime ExpiryDate { get; set; }

    public bool IsUsed { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual User User { get; set; } = null!;
}
