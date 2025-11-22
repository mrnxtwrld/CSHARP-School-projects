using CMCS.Prototype.Data;
using CMCS.Prototype.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace CMCS.Prototype.Services
{
    public class ApprovalWorkflow : IApprovalWorkflow
    {
        private readonly ApplicationDbContext _db;
        public ApprovalWorkflow(ApplicationDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public async Task<List<string>> EvaluateFlagsAsync(Claim claim)
        {
            if (claim == null) throw new ArgumentNullException(nameof(claim));

            var flags = new List<string>();

            // Example business rules:
            if (claim.Hours > 160) flags.Add("ExceededHours");
            if (claim.Documents == null || !claim.Documents.Any()) flags.Add("MissingDocuments");

            if (claim.LecturerId.HasValue)
            {
                var lec = await _db.Lecturers.FindAsync(claim.LecturerId.Value);
                if (lec != null && Math.Abs(lec.HourlyRate - claim.HourlyRate) > 0.01)
                    flags.Add("RateMismatch");
            }

            return flags;
        }

        public async Task AdvanceAsync(Claim claim, string actorRole)
        {
            if (claim == null) throw new ArgumentNullException(nameof(claim));

            var flags = await EvaluateFlagsAsync(claim);
            claim.SystemFlags = flags ?? new List<string>();
            claim.AuditTrail ??= new List<string>();

            // If no flags, auto advance to CoordinatorReview when submitted by Lecturer
            if (!flags.Any())
            {
                if (string.Equals(actorRole, "Lecturer", StringComparison.OrdinalIgnoreCase)
                    && (string.IsNullOrWhiteSpace(claim.Status) || claim.Status == "Submitted"))
                {
                    claim.Status = "CoordinatorReview";
                    claim.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Auto-verified (no flags)");
                }
            }
            else
            {
                // If there are flags, leave status as Submitted (or add special status)
                claim.Status = claim.Status ?? "Submitted";
                claim.AuditTrail.Add($"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Flags detected: {string.Join(',', flags)}");
            }

            // Note: this method intentionally does NOT call _db.SaveChangesAsync()
            // so the caller can control transaction/save timing.
        }
    }
}

