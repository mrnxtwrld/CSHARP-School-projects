

using CMCS.Prototype.Data;
using CMCS.Prototype.Models;
using CMCS.Prototype.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCS.Prototype.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IApprovalWorkflow _workflow;
        public ClaimsApiController(ApplicationDbContext db, IApprovalWorkflow workflow)
        {             _db = db;
            _workflow = workflow;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.Claims.Include(c => c.Documents).Include(c => c.Lecturer).ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _db.Claims.Include(x => x.Documents).Include(x => x.Lecturer).FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpPost]
        [Authorize(Roles = "Lecturer")]
        public async Task<IActionResult> Create([FromBody] Claim dto)
        {
            // Basic mapping or use a DTO type
            dto.Status = "Submitted";
            _db.Claims.Add(dto);
            await _workflow.AdvanceAsync(dto, "Lecturer");
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        [HttpPost("{id}/approve")]
        [Authorize(Roles = "ProjectCoordinator,AcademicManager")]
        public async Task<IActionResult> Approve(int id)
        {
            var claim = await _db.Claims.Include(c => c.Documents).FirstOrDefaultAsync(c => c.Id == id);
            if (claim == null) return NotFound();

            var role = User.IsInRole("AcademicManager") ? "AcademicManager" : "ProjectCoordinator";
            if (role == "ProjectCoordinator")
            {
                claim.Status = "CoordinatorReview";
                claim.CoordinatorComment = $"Approved by Coordinator at {DateTime.UtcNow:yyyy-MM-dd HH:mm}";
                claim.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Approved by Coordinator");
            }
            else if (role == "AcademicManager")
            {
                claim.Status = "Approved";
                claim.ManagerComment = $"Approved by Manager at {DateTime.UtcNow:yyyy-MM-dd HH:mm}";
                claim.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Approved by Manager");
            }
            await _db.SaveChangesAsync();
            return Ok(claim);
        }

        [HttpPost("{id}/reject")]
        [Authorize(Roles = "ProjectCoordinator,AcademicManager")]
        public async Task<IActionResult> Reject(int id, [FromBody] string comment)
        {
            var claim = await _db.Claims.Include(c => c.Documents).FirstOrDefaultAsync(c => c.Id == id);
            if (claim == null) return NotFound();

            claim.Status = "Rejected";
            var who = User.IsInRole("AcademicManager") ? "AcademicManager" : "ProjectCoordinator";
            claim.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Rejected by {who}. Comment: {comment}");
            if (who == "AcademicManager") claim.ManagerComment = comment; else claim.CoordinatorComment = comment;

            await _db.SaveChangesAsync();
            return Ok(claim);
        }
    }
}
