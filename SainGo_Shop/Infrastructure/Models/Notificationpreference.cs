using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Notificationpreference
{
    public string Id { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public string NotificationType { get; set; } = null!;

    public bool? ReceiveInApp { get; set; }

    public bool? ReceiveEmail { get; set; }

    public bool? ReceiveSms { get; set; }

    public bool? ReceivePush { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
