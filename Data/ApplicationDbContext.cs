using FlightCompensationApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightCompensationApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Airport> Airports { get; set; }
        public DbSet<DelayReason> DelayReasons { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Claim> Claims { get; set; }

        public DbSet<CheckHistory> CheckHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.DepartureAirport)
                .WithMany()
                .HasForeignKey(f => f.DepartureAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.ArrivalAirport)
                .WithMany()
                .HasForeignKey(f => f.ArrivalAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Claim>()
                .HasOne(c => c.ReportedDelayReason)
                .WithMany()
                .HasForeignKey(c => c.ReportedDelayReasonId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Claim>()
                .HasOne(c => c.ReportedDelayReason)
                .WithMany()
                .HasForeignKey(c => c.ReportedDelayReasonId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Claim>()
                .HasOne(c => c.Flight)
                .WithMany()
                .HasForeignKey(c => c.FlightId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}