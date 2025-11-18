using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Transaction
{
    public string Id { get; set; } = null!;

    public string OrderId { get; set; } = null!;

    public string? Gateway { get; set; }

    public string? TransactionCode { get; set; }

    public decimal Amount { get; set; }

    public string? Status { get; set; }

    public string? Message { get; set; }

    public string? ResponseData { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? PaidAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}
