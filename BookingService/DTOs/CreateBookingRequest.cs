namespace BookingService.DTOs
{
    public class CreateBookingRequest
    {
        public string ClientName { get; set; } = string.Empty;

        public List<BookingSelectionRequest> Selections { get; set; } = new();
    }
}