namespace CinemaService.Models
{
    public class ShowSeat
    {
        public int ShowId { get; set; }
        public int SeatId { get; set; }
        public bool IsAvailable { get; set; }
        public Guid? BookingId { get; set; } //BookingId è nullable perché un posto disponibile non appartiene ad alcuna prenotazione.
    }
}
