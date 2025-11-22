using System.ComponentModel.DataAnnotations;

namespace EventEaseMVC.Models
{
    public class Venue
    {
        public int VenueId { get; set; }

        [Display(Name = "Venue Name")]
        public string VenueName { get; set; }

        [Display(Name = "Location")]
        public string Location { get; set; }

        [Display(Name = "Capacity")]
        public int Capacity { get; set; }

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }
        [Display(Name = "Available?")]
        public bool IsAvailable { get; set; } = true;
        // navigation properties
        public ICollection<Event> Events { get; set; } = new List<Event>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}


