namespace CinemaService.Models
{
    public class Show
    {
        public int Id { get; set; }

        public string MovieTitle { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public int AuditoriumId { get; set; }

        public List<ShowSeats> ShowSeats { get; set; } = [];
    }
}
