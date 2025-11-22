using EventEaseMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace EventEaseMVC.Data
{
    public class EaseEventDbContext : DbContext 
    {//DbSets represent  collections of entities in the database
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Event> Events { get; set; } 
        public DbSet<Venue> Venues { get; set; }
        public DbSet<BookingViewModel> BookingView { get; set; }

        public EaseEventDbContext(DbContextOptions<EaseEventDbContext> options) : base(options) { }
        public DbSet<EventType> EventTypes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {
            // Configure the Event-Venue relationship
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Venue)
                .WithMany(v => v.Events)
                .HasForeignKey(e => e.VenueId)
                .OnDelete(DeleteBehavior.Restrict);  // Changed from Cascade to Restrict
           
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Event)
                .WithMany(e => e.Bookings)
            .HasForeignKey(b => b.EventId)
            .OnDelete(DeleteBehavior.Restrict);// Prevent double bookings

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Venue)
                .WithMany(v => v.Bookings)
                .HasForeignKey(b => b.VenueId)
                .OnDelete(DeleteBehavior.Restrict);// foreign key is 

            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.VenueId, b.EventId })
                .IsUnique();

            modelBuilder.Entity<BookingViewModel>(eb =>
            {
                eb.HasNoKey();
                eb.ToView("BookingView");
            });
        }

    }
}
