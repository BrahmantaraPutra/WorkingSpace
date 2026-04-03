using System;
using System.Collections.Generic;

namespace WorkingSpace.Models;

public partial class Booking
{
    public int BookingId { get; set; }

    public int UserId { get; set; }

    public int SpaceId { get; set; }

    public string BookingKode { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Space Space { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
