using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Systemsetting
{
    public string Id { get; set; } = null!;

    public string SettingKey { get; set; } = null!;

    public string? SettingValue { get; set; }

    public string? Description { get; set; }

    public string? ValueType { get; set; }

    public bool? IsEditable { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
