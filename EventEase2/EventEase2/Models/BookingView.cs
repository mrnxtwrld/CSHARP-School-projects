using System;
using System.Collections.Generic;

namespace EventEase2.Models;

public partial class BookingView
{
    public int BookingId { get; set; }

    public string VenueName { get; set; } = null!;

    public string VenueLocation { get; set; } = null!;

    public int VenueCapacity { get; set; }

    public string EventName { get; set; } = null!;

    public DateTime EventDate { get; set; }

    public string EventDescription { get; set; } = null!;

    public DateTime BookingDate { get; set; }
}
