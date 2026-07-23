namespace BookingService.DTOs
{
    public class BookingSelectionRequest
    {
        public int ShowId { get; set; }

        public List<int>? SeatIds { get; set; }

        public int? NumberOfSeats { get; set; }
    }
}
