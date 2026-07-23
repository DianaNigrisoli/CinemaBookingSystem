namespace BookingService.DTOs
{
    public class ReserveAvailableSeatsRequest
    {
        public Guid BookingId { get; set; } 

        public int NumberOfSeats { get; set; }
    }
}