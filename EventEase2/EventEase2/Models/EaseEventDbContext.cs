using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EventEase2.Models;

public partial class EaseEventDbContext : DbContext
{
    public EaseEventDbContext()
    {
    }

    public EaseEventDbContext(DbContextOptions<EaseEventDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<BookingView> BookingViews { get; set; }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<Venue> Venues { get; set; }
    public DbSet<EventType> EventTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:easeeventmvc1.database.windows.net,1433;Initial Catalog=easeEventDb;Persist Security Info=False;User ID=lwanga;Password=Mpisane14@;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasIndex(e => e.EventId, "IX_Bookings_EventId");

            entity.HasIndex(e => e.VenueId, "IX_Bookings_VenueId");

            entity.Property(e => e.CustomerName)
                .HasMaxLength(100)
                .HasDefaultValue("");

            entity.HasOne(d => d.Event).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.EventId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Venue).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.VenueId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<BookingView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BookingView");

            entity.Property(e => e.EventDescription).HasMaxLength(1000);
            entity.Property(e => e.EventName).HasMaxLength(255);
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasIndex(e => e.VenueId, "IX_Events_VenueId");

            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.EventName).HasMaxLength(255);
            entity.Property(e => e.Location).HasMaxLength(500);

            entity.HasOne(d => d.Venue).WithMany(p => p.Events).HasForeignKey(d => d.VenueId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
