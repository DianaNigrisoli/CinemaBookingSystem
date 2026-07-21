namespace CinemaService.DTOs
// DTO (Data Transfer Object) rappresenta i dati ricevuti dall’API, senza usare direttamente il modello interno
{
    public class ReserveSeatRequest
    {
        public Guid BookingId { get; set; }

    }
}
