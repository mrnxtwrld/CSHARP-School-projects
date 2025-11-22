using System.ComponentModel.DataAnnotations;

namespace EventEase2.Models
{
    public class EventType
    {
        public int EventTypeId { get; set; }

        [Required]
        [StringLength(100)]
        public string TypeName { get; set; }

        // Navigation
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
