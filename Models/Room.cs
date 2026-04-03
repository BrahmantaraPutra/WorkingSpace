using System;
using System.Collections.Generic;

namespace WorkingSpace.Models;

public partial class Room
{
    public int RoomId { get; set; }

    public string? Eqipment { get; set; }

    public int SpaceId { get; set; }

    public double Price { get; set; }

    public byte[]? Foto { get; set; }

    public string? RoomNumber { get; set; }

    public virtual Space Space { get; set; } = null!;
}
