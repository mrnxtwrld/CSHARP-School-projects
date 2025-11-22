namespace EventEaseMVC.Models
{
    public class BookingViewModel
    {
        public int BookingId { get; set; }
        public string VenueName { get; set; }
        public string VenueLocation { get; set; }
        public int VenueCapacity { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public string EventDescription { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
