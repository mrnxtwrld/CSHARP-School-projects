using System.Security.Claims;
using CMCS.Prototype.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CMCS.Prototype.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Models.Claim> Claims { get; set; }
        public DbSet<ClaimDocument> ClaimDocuments { get; set; }
        public DbSet<Lecturer> Lecturers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // configure relationships
            builder.Entity<Models.Claim>()
                .HasMany(c => c.Documents)
                .WithOne(d => d.Claim)
                .HasForeignKey(d => d.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);

            // simple seed example (optional)
            builder.Entity<Lecturer>().HasData(
                new Lecturer { Id = 1, FullName = "Alice M.", HourlyRate = 350.0, Email = "alice@example.com" },
                new Lecturer { Id = 2, FullName = "Bob T.", HourlyRate = 300.0, Email = "bob@example.com" }
            );
        }
    }
}

