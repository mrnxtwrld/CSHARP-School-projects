using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEaseMVC.Models;
using EventEaseMVC.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventEaseMVC.Controllers
{
    public class BookingsController : Controller
    {
        private readonly EaseEventDbContext _context;

        public BookingsController(EaseEventDbContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index(string searchString)
        {
            var query = from booking in _context.Bookings
                        join venue in _context.Venues on booking.VenueId equals venue.VenueId
                        join @event in _context.Events on booking.EventId equals @event.EventId
                        select new BookingViewModel
                        {
                            BookingId = booking.BookingId,
                            VenueName = venue.VenueName,
                            VenueLocation = venue.Location,
                            VenueCapacity = venue.Capacity,
                            EventName = @event.EventName,
                            EventDate = @event.EventDate,
                            EventDescription = @event.Description,
                            BookingDate = booking.BookingDate
                        };

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(b =>
                    b.EventName.Contains(searchString) ||
                    b.BookingId.ToString() == searchString);
            }

            return View(await query.ToListAsync());
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName");
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,VenueId,EventId")] Booking booking)
        {
            // Check if venue is already booked for this event
            if (await _context.Bookings.AnyAsync(b => b.VenueId == booking.VenueId && b.EventId == booking.EventId))
            {
                ModelState.AddModelError("", "This venue is already booked for the selected event");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    booking.BookingDate = DateTime.Now;
                    _context.Add(booking);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Booking created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving the booking.");
                }
            }

            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "EventName", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "VenueName", booking.VenueId);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Booking deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}




