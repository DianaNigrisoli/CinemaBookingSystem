using CinemaService.Models;
using Microsoft.AspNetCore.Mvc;

namespace CinemaService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShowsController : ControllerBase
    {
        private static readonly List<Show> Shows = // Simulated in-memory data store - TODO: Replace with a database or other persistent storage in a real application
        [
            new Show
            {
                Id = 1,
                MovieTitle = "When Harry Met Sally",
                StartTime = DateTime.Today.AddHours(18),
                AuditoriumId = 1
            },
            new Show
            {
                Id = 2,
                MovieTitle = "The Matrix",
                StartTime = DateTime.Today.AddHours(21),
                AuditoriumId = 2
            }
        ];

        [HttpGet]
        public ActionResult<IEnumerable<Show>> GetShows()
        {
            return Ok(Shows);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Show> GetShowById(int id)
        {
            Show? show = Shows.FirstOrDefault(show => show.Id == id);

            if (show is null)
            {
                return NotFound(new
                {
                    message = $"Show with ID {id} was not found."
                });
            }

            return Ok(show);
        }
    }
}