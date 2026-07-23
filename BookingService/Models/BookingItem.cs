using System.Text.Json.Serialization;
namespace BookingService.Models

{
    // Booking 1 ─────── N BookingItem
    // A reservation can include multiple seats, while each BookingItem belongs to only one reservation.
    public class BookingItem
    {

        public int Id { get; set; }
        public Guid BookingId { get; set; }
        public int ShowId { get; set; }
        public int SeatId { get; set; }

        // Navigation property used by Entity Framework to access
        // the Booking associated with this BookingItem.
        [JsonIgnore] // Prevents circular references during JSON serialization
    public Booking Booking { get; set; } = null!;


    }
}
