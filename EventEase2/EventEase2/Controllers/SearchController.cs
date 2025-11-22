using EventEase2.Models;
using EventEase2.Models.ViewModels;

using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEase2.Controllers
{
    public class SearchController : Controller
    {
        private readonly EaseEventDbContext _context;

        public SearchController(EaseEventDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? eventTypeId, DateTime? startDate, DateTime? endDate, bool? onlyAvailableVenues)
        {
            var query = _context.Events
                .Include(e => e.Venue)
                .Include(e => e.EventType)
                .AsQueryable();

            if (eventTypeId.HasValue)
                query = query.Where(e => e.EventTypeId == eventTypeId);

            if (startDate.HasValue)
                query = query.Where(e => e.EventDate >= startDate);

            if (endDate.HasValue)
                query = query.Where(e => e.EventDate <= endDate);

            if (onlyAvailableVenues.HasValue && onlyAvailableVenues.Value)
                query = query.Where(e => e.Venue.IsAvailable);

            var eventTypes = await _context.EventTypes
                .Select(et => new SelectListItem
                {
                    Value = et.EventTypeId.ToString(),
                    Text = et.TypeName
                })
                .ToListAsync();

            var viewModel = new SearchViewModel
            {
                EventTypeId = eventTypeId,
                StartDate = startDate,
                EndDate = endDate,
                OnlyAvailableVenues = onlyAvailableVenues,
                EventTypes = eventTypes,
                Results = await query.ToListAsync()
            };

            return View(viewModel);
        }
    }
}
