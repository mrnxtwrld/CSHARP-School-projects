using System;
using System.Linq;
using CMCS.Prototype.Models;
using Microsoft.EntityFrameworkCore;

namespace CMCS.Prototype.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // apply migrations
            context.Database.Migrate();

            if (!context.Lecturers.Any())
            {
                context.Lecturers.AddRange(
                    new Lecturer { FullName = "Alice M.", HourlyRate = 350.0, Email = "alice@example.com" },
                    new Lecturer { FullName = "Bob T.", HourlyRate = 300.0, Email = "bob@example.com" }
                );
                context.SaveChanges();
            }

            if (!context.Claims.Any())
            {
                var lec = context.Lecturers.First();
                var claim = new Claim
                {
                    LecturerId = lec.Id,
                    ClaimMonth = DateTime.UtcNow.ToString("yyyy-MM"),
                    Hours = 8,
                    HourlyRate = lec.HourlyRate,
                    Status = "Submitted",
                    LecturerNotes = "Seeded claim"
                };
                claim.AuditTrail = new System.Collections.Generic.List<string> { $"{DateTime.UtcNow:yyyy-MM-dd HH:mm} Seeded claim" };
                context.Claims.Add(claim);
                context.SaveChanges();
            }
        }
    }
}
