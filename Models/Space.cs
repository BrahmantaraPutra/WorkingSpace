using System;
using System.Collections.Generic;

namespace WorkingSpace.Models;

public partial class Space
{
    public int SpaceId { get; set; }

    public string Name { get; set; } = null!;

    public string Location { get; set; } = null!;

    public int Capacity { get; set; }

    public string Type { get; set; } = null!;

    public byte[]? Foto { get; set; }

    public decimal? Price { get; set; }

    public string? Equipment { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
