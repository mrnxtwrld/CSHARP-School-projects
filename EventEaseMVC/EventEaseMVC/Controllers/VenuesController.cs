using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEaseMVC.Models;
using EventEaseMVC.Data;
using Azure.Storage.Blobs;

namespace EventEaseMVC.Controllers
{
    [Route("Venues")]
    public class VenuesController : Controller
    {
        private readonly EaseEventDbContext _context;
        private readonly BlobStorageService _blobService;

        public VenuesController(EaseEventDbContext context, BlobStorageService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        // GET: Venues
        [HttpGet]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Venues.ToListAsync());
        }

        // GET: Venues/Details/5
        [HttpGet("Details/{id:int}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues
                .Include(v => v.Events)
                .FirstOrDefaultAsync(m => m.VenueId == id);

            if (venue == null) return NotFound();

            return View(venue);
        }

        // GET: Venues/Create
        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( Venue venue, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                
                    if (imageFile != null &&imageFile.Length > 0)
                    {
                        venue.ImageUrl = await _blobService.UploadFileAsync(imageFile);
                    }

                    _context.Add(venue);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Venue created successfully!";
                    return RedirectToAction(nameof(Index));
                
                
            }
            TempData["ErrorMessage"] = "Error creating venue.";
            return View(venue);
        }

        // GET: Venues/Edit/5
        [HttpGet("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues.FindAsync(id);
            if (venue == null) return NotFound();

            return View(venue);
        }

        [HttpPost("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VenueId,VenueName,Location,Capacity,ImageUrl")] Venue venue, IFormFile imageFile)
        {
            if (id != venue.VenueId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingVenue = await _context.Venues.FindAsync(id);
                    if (existingVenue == null)
                        return NotFound();

                    existingVenue.VenueName = venue.VenueName;
                    existingVenue.Location = venue.Location;
                    existingVenue.Capacity = venue.Capacity;

                    if (imageFile != null && imageFile.Length > 0)
                    {
                        existingVenue.ImageUrl = await _blobService.UploadFileAsync(imageFile);
                    }

                    _context.Update(existingVenue);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Venue updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Venues.Any(e => e.VenueId == venue.VenueId))
                        return NotFound();
                    throw;
                }
            }

            TempData["ErrorMessage"] = "Error updating venue.";
            return View(venue);
        }

        // GET: Venues/Delete/5
        [HttpGet("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues
                .Include(v => v.Events)
                .Include(v => v.Bookings)
                .FirstOrDefaultAsync(m => m.VenueId == id);

            if (venue == null) return NotFound();

            if (venue.Events?.Any() == true || venue.Bookings?.Any() == true)
            {
                TempData["ErrorMessage"] = "Cannot delete venue with associated events or bookings";
                return RedirectToAction(nameof(Index));
            }

            return View(venue);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venues
                .Include(v => v.Events)
                .Include(v => v.Bookings)
                .FirstOrDefaultAsync(v => v.VenueId == id);

            if (venue == null) return NotFound();

            if (venue.Events?.Any() == true || venue.Bookings?.Any() == true)
            {
                TempData["ErrorMessage"] = "Cannot delete venue with associated events or bookings";
                return RedirectToAction(nameof(Index));
            }

            // Delete associated image
            if (!string.IsNullOrEmpty(venue.ImageUrl))
            {
                await _blobService.DeleteFileAsync(venue.ImageUrl);
            }

            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Venue deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(e => e.VenueId == id);
        }
    }
}