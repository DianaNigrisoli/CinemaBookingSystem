namespace CinemaService.Models
{
    public class ShowSeats
    {
        public int ShowId { get; set; }
        public int SeatId { get; set; }
        public bool IsAvailable { get; set; } = true;
        public Guid? BookingId { get; set; } //BookingId è nullable perché un posto disponibile non appartiene ad alcuna prenotazione.
        public Show Show { get; set; } = null!;
        public Seat Seat { get; set; } = null!;
    }
}
