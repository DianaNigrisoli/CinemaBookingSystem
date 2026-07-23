using BookingService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BookingService.Data
{
    public class BookingDbContext : DbContext
    {
        public BookingDbContext(
            DbContextOptions<BookingDbContext> options)
            : base(options)
        {
        }
        /// Database tables for bookings and the individual seats
        // included in each booking.
        public DbSet<Booking> Bookings => Set<Booking>();

        public DbSet<BookingItem> BookingItems => Set<BookingItem>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BookingItem>()
                .HasOne(bookingItem => bookingItem.Booking)
                .WithMany(booking => booking.BookingItems)
                .HasForeignKey(bookingItem => bookingItem.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        //BookingItem has one Booking. Booking has many BookingItems. BookingId is the foreign key. Deleting Booking deletes its BookingItems
    }
}
