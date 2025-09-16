using System;
using System.Collections.Generic;

namespace DataLayer.Entities;

public partial class Notification : BaseEntity
{
    // public string NotificationId { get; set; }

    public string? UserId { get; set; }

    public string? Title { get; set; }

    public string? Message { get; set; }

    public string? Status { get; set; }

    public virtual User? User { get; set; }
}
