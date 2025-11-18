using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Logerror
{
    public string Id { get; set; } = null!;

    public DateTime? CreateDate { get; set; }

    public string? LogContent { get; set; }

    public int? StatusId { get; set; }

    public string? ProcessContent { get; set; }

    public int? TypeLog { get; set; }

    public string? CreateBy { get; set; }
}
