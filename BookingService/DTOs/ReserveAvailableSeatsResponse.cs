namespace BookingService.DTOs
{
    public class ReserveAvailableSeatsResponse
    {
        public Guid BookingId { get; set; }

        public int ShowId { get; set; }

        public List<ReservedSeatResponse> Seats { get; set; } = new();
    }

    public class ReservedSeatResponse
    {
        public int SeatId { get; set; }

        public string Row { get; set; } = string.Empty;

        public int Number { get; set; }
    }
}