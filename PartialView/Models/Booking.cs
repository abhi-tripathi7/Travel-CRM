using System;
using System.Collections.Generic;

namespace PartialView.Models;

public partial class Booking
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? Activities { get; set; }

    public string? HotelDetails { get; set; }

    public string? TransportDetails { get; set; }

    public string? Notes { get; set; }
}
