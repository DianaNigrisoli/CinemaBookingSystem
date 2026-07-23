using CinemaService.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaService.Data
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(
            DbContextOptions<CinemaDbContext> options)
            : base(options)
        {
        }

        // Tre tabelle: Shows, Seats e ShowSeats. La tabella ShowSeats rappresenta la relazione molti-a-molti tra Shows e Seats.
        public DbSet<Show> Shows => Set<Show>();

        public DbSet<Seat> Seats => Set<Seat>();

        public DbSet<ShowSeats> ShowSeats => Set<ShowSeats>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ShowSeats>()
                .HasKey(showSeat => new
                {
                    showSeat.ShowId,
                    showSeat.SeatId
                });

            modelBuilder.Entity<ShowSeats>()
                .HasOne(showSeat => showSeat.Show)
                .WithMany(show => show.ShowSeats)
                .HasForeignKey(showSeat => showSeat.ShowId);

            //modelBuilder.Entity<ShowSeats>()
            //   .HasOne(showSeat => showSeat.Seat)
            //    .WithMany(seat => seat.ShowSeats)
            //   .HasForeignKey(showSeat => showSeat.SeatId);
        }
    }
}