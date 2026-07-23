using CinemaService.Data;
using CinemaService.DTOs;
using CinemaService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

/// Provides APIs to retrieve seat information and manage seat
/// availability for each show.

namespace CinemaService.Controllers
{   // Controller responsible for exposing seat-related endpoints,
    // including seat retrieval, availability checks and reservation management.
    [ApiController]
    [Route("api")]
    public class SeatsController : ControllerBase
    {
        // Entity Framework database context injected through Dependency Injection.
        private readonly CinemaDbContext _context;

        public SeatsController(CinemaDbContext context)
        {
            // Store the DbContext instance for database access.
            _context = context;
        }

        // Returns all seats belonging to a specific auditorium.
        [HttpGet("auditoriums/{auditoriumId:int}/seats")]
        public async Task<ActionResult<IEnumerable<Seat>>> GetSeatsByAuditorium(
            int auditoriumId)
        {
            // Retrieve seats ordered by row and seat number for a predictable layout.
            // Join ShowSeats with Seats to return seat information together
            // with the availability status for the selected show.
            List<Seat> auditoriumSeats = await _context.Seats
                .Where(seat => seat.AuditoriumId == auditoriumId)
                .OrderBy(seat => seat.Row)
                .ThenBy(seat => seat.Number)
                .ToListAsync();

            if (auditoriumSeats.Count == 0)
            {
                return NotFound(new
                {
                    message = $"No seats were found for auditorium {auditoriumId}."
                });
            }

            return Ok(auditoriumSeats);
        }

        // Returns all seats for a specific show, including their availability status.
        [HttpGet("shows/{showId:int}/seats")]
        public async Task<ActionResult> GetSeatsByShow(int showId)
        {
            bool showExists = await _context.Shows
                .AnyAsync(show => show.Id == showId);

            if (!showExists)
            {
                return NotFound(new
                {
                    message =
                        $"Show with ID {showId} was not found."
                });
            }

            var seats = await _context.ShowSeats
                .AsNoTracking()
                .Where(showSeat => showSeat.ShowId == showId)
                .Select(showSeat => new
                    {
                        showSeat.Seat.Id,
                        showSeat.Seat.AuditoriumId,
                        showSeat.Seat.Row,
                        showSeat.Seat.Number,
                        showSeat.IsAvailable
                    })
                .OrderBy(seat => seat.Row)
                .ThenBy(seat => seat.Number)
                .ToListAsync();

            if (seats.Count == 0)
            {
                return NotFound(new
                {
                    message = $"No seats were found for show {showId}."
                });
            }

            return Ok(seats);
        }

        // Returns all available seats for a specific show.
        [HttpGet("shows/{showId:int}/available-seats")]
        public async Task<ActionResult> GetAvailableSeats(int showId)
        {
            bool showExists = await _context.Shows
                .AnyAsync(show => show.Id == showId);


            if (!showExists)
            {
                return NotFound(new
                {
                    message =
                        $"Show with ID {showId} was not found."
                });
            }

            var availableSeats = await _context.ShowSeats
                .Where(showSeat =>
                    showSeat.ShowId == showId &&
                    showSeat.IsAvailable)
                .Select(showSeat => new
                    {
                        showSeat.Seat.Id,
                        showSeat.Seat.AuditoriumId,
                        showSeat.Seat.Row,
                        showSeat.Seat.Number
                    })
                .OrderBy(seat => seat.Row)
                .ThenBy(seat => seat.Number)
                .ToListAsync();

            return Ok(availableSeats);
        }

        // Checks the availability of a specific seat for a given show.
        [HttpGet("shows/{showId:int}/seats/{seatId:int}/availability")]
        public async Task<ActionResult> CheckSeatAvailability(int showId, int seatId)
        {
            var seatAvailability = await _context.ShowSeats
                .AsNoTracking()
                    .Where(showSeat =>
                        showSeat.ShowId == showId &&
                        showSeat.SeatId == seatId)
                    .Select(showSeat => new
                    {
                        showSeat.ShowId,
                        showSeat.SeatId,
                        Seat =
                            showSeat.Seat.Row +
                            showSeat.Seat.Number,
                        showSeat.IsAvailable
                    })
                    .FirstOrDefaultAsync();


            if (seatAvailability is null)
            {
                return NotFound(new
                {
                    message =
                        $"Seat {seatId} was not found for show {showId}."
                });
            }

            

            return Ok(seatAvailability);
        }

        // Reserve a specific seat for a show, associating it with a booking ID.
        [HttpPost("shows/{showId:int}/seats/{seatId:int}/reserve")]
        public async Task<ActionResult> ReserveSeat(int showId, int seatId, [FromBody] ReserveSeatRequest request)
        {
            if (request.BookingId == Guid.Empty)
            {
                return BadRequest(new
                {
                    message = "A valid booking ID is required."
                });
            }

            {
                ShowSeats? showSeat = await _context.ShowSeats
                    .Include(item => item.Seat)
                    .FirstOrDefaultAsync(item => item.ShowId == showId &&
                            item.SeatId == seatId);

                if (showSeat is null)
                {
                    return NotFound(new
                    {
                        message = $"Seat {seatId} was not found for show {showId}."
                    });
                }

                if (!showSeat.IsAvailable)
                {
                    return Conflict(new
                    {
                        message = $"Seat {seatId} is already reserved for show {showId}."
                    });
                }

                showSeat.IsAvailable = false;
                showSeat.BookingId = request.BookingId;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Seat reserved successfully.",
                    bookingId = request.BookingId,
                    showId,
                    seatId,
                    seat =  $"{showSeat.Seat.Row}{showSeat.Seat.Number}"
                });
            }
        }


        //Delete a specific seat reservation for a show, releasing it back to available status.
        [HttpDelete("shows/{showId:int}/seats/{seatId:int}/reservation")]
        public async Task<ActionResult> ReleaseSeat(int showId,int seatId,[FromQuery] Guid bookingId)
        {
            if (bookingId == Guid.Empty)
            {
                return BadRequest(new
                {
                    message = "A valid booking ID is required."
                });
            }

            
            ShowSeats? showSeat = await _context.ShowSeats.Include(item => item.Seat).FirstOrDefaultAsync(
                item => item.ShowId == showId &&
                        item.SeatId == seatId);

            if (showSeat is null)
            {
                return NotFound(new
                {
                    message = $"Seat {seatId} was not found for show {showId}."
                });
            }

            if (showSeat.IsAvailable)
            {
                return Conflict(new
                {
                    message = "The seat is not currently reserved."
                });
            }

            if (showSeat.BookingId != bookingId)
            {
                return Conflict(new
                {
                    message = "The seat belongs to a different booking."
                });
            }

            showSeat.IsAvailable = true;
            showSeat.BookingId = null;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Seat reservation cancelled successfully.",
                showId,
                seatId
            });
            
        }

        /// Automatically reserves the requested number of available seats
        /// for a show.
        [HttpPost("shows/{showId:int}/reserve-available-seats")]
        public async Task<ActionResult> ReserveAvailableSeats(
            int showId,
            [FromBody] ReserveAvailableSeatsRequest request)
        {
            if (request.BookingId == Guid.Empty)
            {
                return BadRequest(new
                {
                    message = "A valid booking ID is required."
                });
            }

            if (request.NumberOfSeats <= 0)
            {
                return BadRequest(new
                {
                    message = "The number of seats must be greater than zero."
                });
            }

            bool showExists = await _context.Shows
                .AnyAsync(show => show.Id == showId);

            if (!showExists)
            {
                return NotFound(new
                {
                    message = $"Show with ID {showId} was not found."
                });
            }

            List<ShowSeats> availableSeats = await _context.ShowSeats
                .Include(showSeat => showSeat.Seat)
                .Where(showSeat =>
                    showSeat.ShowId == showId &&
                    showSeat.IsAvailable)
                .OrderBy(showSeat => showSeat.Seat.Row)
                .ThenBy(showSeat => showSeat.Seat.Number)
                .Take(request.NumberOfSeats)
                .ToListAsync();

            if (availableSeats.Count < request.NumberOfSeats)
            {
                return Conflict(new
                {
                    message =
                        $"Only {availableSeats.Count} seats are available " +
                        $"for show {showId}."
                });
            }

            foreach (ShowSeats showSeat in availableSeats)
            {
                showSeat.IsAvailable = false;
                showSeat.BookingId = request.BookingId;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                bookingId = request.BookingId,
                showId,
                seats = availableSeats.Select(showSeat => new
                {
                    seatId = showSeat.SeatId,
                    row = showSeat.Seat.Row,
                    number = showSeat.Seat.Number
                })
            });
        }
    }
}
