using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEaseMVC.Models;
using EventEaseMVC.Data;


namespace EventEaseMVC.Controllers
{
    public class EventsController : Controller
    {
        private readonly EaseEventDbContext _context;
        private readonly BlobStorageService _blobService;

        public EventsController(EaseEventDbContext context, BlobStorageService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        // GET: Events
        public async Task<IActionResult> Index()
        {
            var events = _context.Events.Include(e => e.Venue);
            return View(await events.ToListAsync());
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(m => m.EventId == id);

            if (@event == null) return NotFound();

            return View(@event);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventId,EventName,EventDate,Description,VenueId")] Event @event, IFormFile imageFile)
        {
            // Validate venue availability
            if (@event.VenueId.HasValue && await IsVenueBooked(@event.VenueId.Value, @event.EventDate))
            {
                ModelState.AddModelError("VenueId", "The selected venue is already booked for this date");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null)
                    {
                        @event.ImageUrl = await _blobService.UploadFileAsync(imageFile);
                    }

                    _context.Add(@event);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Event created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving the event.");
                    // Log the exception
                }
            }

            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", @event.VenueId);
            return View(@event);
        }

        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events.FindAsync(id);
            if (@event == null) return NotFound();

            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", @event.VenueId);
            return View(@event);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventId,EventName,EventDate,Description,VenueId,ImageUrl")] Event @event, IFormFile imageFile)
        {
            if (id != @event.EventId) return NotFound();

            // Validate venue availability (excluding current event)
            if (@event.VenueId.HasValue && await IsVenueBooked(@event.VenueId.Value, @event.EventDate, @event.EventId))
            {
                ModelState.AddModelError("VenueId", "The selected venue is already booked for this date");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null)
                    {
                        // Delete old image if exists
                        if (!string.IsNullOrEmpty(@event.ImageUrl))
                        {
                            await _blobService.DeleteFileAsync(@event.ImageUrl);
                        }
                        @event.ImageUrl = await _blobService.UploadFileAsync(imageFile);
                    }

                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Event updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.EventId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", @event.VenueId);
            return View(@event);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(m => m.EventId == id);

            if (@event == null) return NotFound();

            if (@event.Bookings?.Any() == true)
            {
                TempData["ErrorMessage"] = "Cannot delete event with active bookings";
                return RedirectToAction(nameof(Index));
            }

            return View(@event);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @event = await _context.Events
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (@event == null) return NotFound();

            if (@event.Bookings?.Any() == true)
            {
                TempData["ErrorMessage"] = "Cannot delete event with active bookings";
                return RedirectToAction(nameof(Index));
            }

            // Delete associated image
            if (!string.IsNullOrEmpty(@event.ImageUrl))
            {
                await _blobService.DeleteFileAsync(@event.ImageUrl);
            }

            _context.Events.Remove(@event);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Event deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.EventId == id);
        }

        private async Task<bool> IsVenueBooked(int venueId, DateTime eventDate, int? excludeEventId = null)
        {
            var query = _context.Events
                .Where(e => e.VenueId == venueId && e.EventDate.Date == eventDate.Date);

            if (excludeEventId.HasValue)
            {
                query = query.Where(e => e.EventId != excludeEventId.Value);
            }

            return await query.AnyAsync();
        }
    }
}

