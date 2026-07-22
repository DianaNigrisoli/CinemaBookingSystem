using CinemaService.Data;
using CinemaService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace CinemaService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShowsController : ControllerBase
    {
        private readonly CinemaDbContext _context;

        public ShowsController(CinemaDbContext context)
        {
            _context = context;
        }

        /// Returns the list of all available shows
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Show>>> GetShows()
        {
            List<Show> shows = await _context.Shows
                .AsNoTracking()
                .OrderBy(show => show.StartTime)
                .ToListAsync();

            return Ok(shows);
        }

        /// Returns a single show by its identifier.
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Show>>
            GetShowById(int id)
        {
            Show? show = await _context.Shows
                .AsNoTracking() // queste richieste leggono soltanto i dati e non devono modificarli
                .FirstOrDefaultAsync(s => s.Id == id);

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