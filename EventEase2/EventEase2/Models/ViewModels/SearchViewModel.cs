using Microsoft.AspNetCore.Mvc.Rendering;
using EventEase2.Models.ViewModels;

namespace EventEase2.Models.ViewModels
{
    public class SearchViewModel
    {
        public int? EventTypeId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? OnlyAvailableVenues { get; set; }

        // Dropdown list of event types
        public List<SelectListItem> EventTypes { get; set; }

        // Results
        public List<Event> Results { get; set; }
    }
}
