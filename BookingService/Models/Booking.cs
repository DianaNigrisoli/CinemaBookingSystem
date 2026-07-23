namespace BookingService.Models
{
    public class Booking
    {
        public Guid BookingId { get; set; } = Guid.NewGuid();
        public string ClientName { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public List<BookingItem> BookingItems { get; set; } = new();
    }
}
