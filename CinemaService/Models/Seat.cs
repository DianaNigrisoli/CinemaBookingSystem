namespace CinemaService.Models
{
    public class Seat
    {
        public int Id { get; set; }
        public int AuditoriumId { get; set; }
        public string Row { get; set; } = string.Empty;
        public int Number { get; set; }
        public List<ShowSeats> ShowSeats { get; set; } = [];
    }
}