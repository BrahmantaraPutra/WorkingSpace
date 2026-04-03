using System;
using System.Collections.Generic;

namespace WorkingSpace.Models;

public partial class Notification
{
    public int NotifcationId { get; set; }

    public int UserId { get; set; }

    public string Message { get; set; } = null!;

    public string NotificationType { get; set; } = null!;

    public DateTime? SentTime { get; set; }

    public virtual User User { get; set; } = null!;
}
