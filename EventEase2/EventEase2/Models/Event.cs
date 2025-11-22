using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase2.Models;

public partial class Event
{
    public int EventId { get; set; }

    public string EventName { get; set; } = null!;

    public DateTime EventDate { get; set; }

    public string Description { get; set; } = null!;

    public int? VenueId { get; set; }

    public int Capacity { get; set; }

    public string Location { get; set; } = null!;

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual Venue? Venue { get; set; }
    
    public int? EventTypeId { get; set; }

    [ForeignKey("EventTypeId")]
    public EventType EventType { get; set; }

}
