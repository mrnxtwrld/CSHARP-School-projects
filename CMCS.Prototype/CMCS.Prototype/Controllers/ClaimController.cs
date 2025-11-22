using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CMCS.Prototype.Models;
using CMCS.Prototype.Services;
using CMCS.Prototype.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CMCS.Prototype.Controllers
{
    public class ClaimController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly long _maxFileBytes = 10 * 1024 * 1024; // 10MB
        private readonly string[] _allowedExt = new[] { ".pdf", ".docx", ".doc", ".xlsx", ".xls", ".jpg", ".jpeg", ".png" };

        public ClaimController(ApplicationDbContext context, IWebHostEnvironment env)
        {
           _context = context ?? throw new ArgumentNullException(nameof(context));
            _env = env ?? throw new ArgumentNullException(nameof(env));
        }

        // LIST CLAIMS
        public async Task<IActionResult> ListAsync(string role)
        {
            role ??= Request.Query["role"].ToString() ?? "Lecturer";
            ViewBag.Role = role;
            var claims = await _context.Claims.Include(c => c.Documents).Include(c => c.Lecturer).ToListAsync();
            return View(claims);
        }

        // GET: Submit claim form
        [Authorize(Roles = "Lecturer")]
        public async Task<IActionResult> Submit()
        {
            ViewBag.Role = "Lecturer";
            ViewBag.Lecturers = await _context.Lecturers.ToListAsync(); 
            return View(new Claim());
        }

        // POST: Submit claim
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(Claim model, List<IFormFile> files)
        {
            ViewBag.Role = "Lecturer";
            ViewBag.Lecturers = await _context.Lecturers.ToListAsync();

            // Auto-fill system-managed fields
            model.Status ??= "Submitted";
            model.LecturerName ??= "Not Assigned";
            model.ManagerComment ??= "Awaiting Manager Review";
            model.CoordinatorComment ??= "Awaiting Coordinator Review";

            // Remove system-managed fields from ModelState validation
            ModelState.Remove("Status");
            ModelState.Remove("LecturerName");
            ModelState.Remove("ManagerComment");
            ModelState.Remove("CoordinatorComment");
            ModelState.Remove("SystemFlags");

            // If lecturer was selected, enforce authoritative rate & name
            if (model.LecturerId.HasValue)
            {
                var lec = await _context.Lecturers.FindAsync(model.LecturerId.Value);
                if (lec != null)
                {
                    model.HourlyRate = lec.HourlyRate;
                    model.Lecturer = lec;
                    model.LecturerName = lec.FullName;
                }
            }

            // Custom validation
            if (string.IsNullOrWhiteSpace(model.ClaimMonth))
                ModelState.AddModelError(nameof(model.ClaimMonth), "Claim month required");
            if (model.Hours < 0) ModelState.AddModelError(nameof(model.Hours), "Hours must be zero or positive");
            if (model.HourlyRate < 0) ModelState.AddModelError(nameof(model.HourlyRate), "Hourly rate must be zero or positive");

            // If invalid, return view with errors
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Handle file uploads
            var uploadRoot = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
            Directory.CreateDirectory(uploadRoot);

            model.Documents ??= new List<ClaimDocument>();
            var savedFiles = new List<string>();

            //validate and save each file
            if (files != null && files.Any())
            {
                foreach (var f in files)
                {
                    if (f == null || f.Length ==0) continue;
                    if ( f.Length > _maxFileBytes) continue;

                    var ext = Path.GetExtension(f.FileName).ToLowerInvariant();
                    if (!_allowedExt.Contains(ext)) continue;

                    var stored = $"{Guid.NewGuid():N}{ext}";
                    var savePath = Path.Combine(uploadRoot, stored);
                    await using (var outFs = System.IO.File.Create(savePath))
                    {
                        await f.CopyToAsync(outFs);
                        await outFs.FlushAsync();
                    }

                    // Add document to claim
                    var doc = new ClaimDocument
                    {
                        FileName = f.FileName,
                        StoredFileName = stored,
                        ContentType = f.ContentType,
                        Size = f.Length,
                        UploadedAt = DateTime.UtcNow
                    };
                    model.Documents.Add(doc);
                    savedFiles.Add(stored);
                }
            }
            // initialize audit & flags lists if null
            model.AuditTrail = model.AuditTrail ?? new List<string>();
            model.SystemFlags = model.SystemFlags ?? new List<string>();
            model.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Submitted by {model.LecturerName}");

            //run automated checks
            RunAutomatedChecks(model);

            //persist claim and documents
            _context.Claims.Add(model);
            await _context.SaveChangesAsync();

  
           

            TempData["Success"] = "Claim submitted successfully!";
            return RedirectToAction("Details", new {id = model.Id, role = "Lecturer"});
        }

        // VIEW CLAIM DETAILS
        public async Task<IActionResult> Details(int id, string role)
        {
            var claim = await _context.Claims
                .Include(c => c.Documents)
                .Include(c => c.Lecturer)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim == null) return NotFound();

            // re-run automated checks
            RunAutomatedChecks(claim);
            await _context.SaveChangesAsync();

            role ??= Request.Query["role"].ToString() ?? "Lecturer";
            ViewBag.Role = role;
            return View(claim);
        }

        // QUEUE FOR COORDINATOR
        [Authorize(Roles = "ProjectCoordinator")]
        public async Task<IActionResult> CoordinatorList(string role)
        {
            role ??= Request.Query["role"].ToString() ?? "ProjectCoordinator";
            ViewBag.Role = role;

            var pending = await _context.Claims
                .Include(c => c.Lecturer)
                .Where(c => c.Status == "Submitted" || c.Status == "CoordinatorReview")
                .ToListAsync();
            return View("Queue", pending);
        }

        // QUEUE FOR MANAGER
        [Authorize(Roles = "AcademicManager")]
        public async Task<IActionResult> ManagerList(string role)
        {
            role ??= Request.Query["role"].ToString() ?? "AcademicManager";
            ViewBag.Role = role;
            var pending = await _context.Claims
                .Include(c => c.Lecturer)
                .Where(c => c.Status == "CoordinatorReview" || c.Status == "ManagerReview")
                .ToListAsync();
            return View("Queue", pending);
        }

        // APPROVE CLAIM
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, string role)
        {
            var claim = await _context.Claims
                .Include(c => c.Documents)
                .Include(c => c.Lecturer)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (claim != null)
            {
                claim.AuditTrail = claim.AuditTrail ?? new List<string>();

                if (role == "ProjectCoordinator")
                {
                    claim.Status = "CoordinatorReview";
                    claim.CoordinatorComment = $"Approved by Coordinator at {DateTime.UtcNow:yyyy-MM-dd HH:mm}";
                    claim.AuditTrail = claim.AuditTrail ?? new List<string>();
                    claim.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Approved by Coordinator");
                }
                else if (role == "AcademicManager")
                {
                    claim.Status = "Approved";
                    claim.ManagerComment = $"Approved by Manager at {DateTime.UtcNow:yyyy-MM-dd HH:mm}";
                    claim.AuditTrail = claim.AuditTrail ?? new List<string>();
                    claim.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Approved by Manager");
                }
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(role == "ProjectCoordinator" ? "CoordinatorList" : "ManagerList", new { role });
        }

        // REJECT CLAIM
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string role, string comment)
        {
            var claim = await _context.Claims.FirstOrDefaultAsync(c => c.Id == id);
            if (claim != null)
            {
                claim.Status = "Rejected";
                var who = role ?? "Reviewer";
                var cm = string.IsNullOrWhiteSpace(comment) ? "" : $" Comment: {comment}";
                claim.AuditTrail = claim.AuditTrail ?? new List<string>();
                claim.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Rejected by {who}.{cm}");

                if (role == "ProjectCoordinator") claim.CoordinatorComment = comment;
                if (role == "AcademicManager") claim.ManagerComment = comment;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(role == "ProjectCoordinator" ? "CoordinatorList" : "ManagerList", new { role });
        }

        // DOWNLOAD DOCUMENT
        public async Task<IActionResult> DownloadDocument(int claimId, int docId)
        {
          

            var doc = await _context.ClaimDocuments.FirstOrDefaultAsync(d => d.Id == docId && d.ClaimId == claimId);
            if (doc == null) return NotFound();

            var filePath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", doc.StoredFileName);
            if (!System.IO.File.Exists(filePath)) return NotFound();

            var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(bytes, doc.ContentType ?? "application/octet-stream", doc.FileName);
        }

        // AUTOMATED CHECKS
        private void RunAutomatedChecks(Claim claim)
        {
            claim.SystemFlags = claim.SystemFlags ?? new List<string>();
            claim.SystemFlags.Clear();

            // Rule: too many hours in a month (example limit 160)
            if (claim.Hours > 160) claim.SystemFlags.Add("ExceededHoursLimit");

            // Rule: missing documents
            if (claim.Documents == null || !claim.Documents.Any()) claim.SystemFlags.Add("MissingDocuments");

            // Rule: rate mismatch with lecturer record
            if (claim.LecturerId.HasValue)
            {
                var lec = _context.Lecturers.Find(claim.LecturerId.Value);
                if (lec != null && Math.Abs(lec.HourlyRate - claim.HourlyRate) > 0.001)
                    claim.SystemFlags.Add("RateMismatch");
            }

            // Auto-advance if no flags
            if (!claim.SystemFlags.Any() && claim.Status == "Submitted")
            {
                claim.Status = "CoordinatorReview";
                claim.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Auto-verified (no flags)");
            }
        }
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> ExportInvoices(string month = null)
        {
            var q = _context.Claims.Include(c => c.Lecturer).Where(c => c.Status == "Approved");
            if (!string.IsNullOrWhiteSpace(month)) q = q.Where(c => c.ClaimMonth == month);

            var list = await q.ToListAsync();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("ClaimId,Lecturer,Month,Hours,Rate,Total");

            foreach (var c in list)
                sb.AppendLine($"{c.Id},\"{c.Lecturer?.FullName}\",{c.ClaimMonth},{c.Hours},{c.HourlyRate},{c.Total}");

            var bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", $"invoices_{DateTime.UtcNow:yyyyMMdd}.csv");
        }


    }
}
