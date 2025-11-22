// Models/Event.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEaseMVC.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required]
        [StringLength(255)]
        public string EventName { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [StringLength(500)]
        public string Location { get; set; }

        [Range(1, 100000)]
        public int Capacity { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        

        [ForeignKey("VenueId")]
        [Required(ErrorMessage = "Venue selection is required")]
        public int? VenueId { get; set; }
        public Venue Venue { get; set; }
        public int? EventTypeId { get; set; }

        [ForeignKey("EventTypeId")]
        public EventType EventType { get; set; }
        //navigation property
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    }
}





