using System;
using System.Collections.Generic;

namespace WorkingSpace.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int BookingId { get; set; }

    public double Amount { get; set; }

    public string? PaymentsMethod { get; set; }

    public DateTime? PaymentDate { get; set; }

    public virtual Booking Booking { get; set; } = null!;
}
