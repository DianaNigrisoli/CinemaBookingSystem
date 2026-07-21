using CinemaService.DTOs;
using CinemaService.Models;
using Microsoft.AspNetCore.Mvc;

namespace CinemaService.Controllers
{
    [ApiController]
    [Route("api")]
    public class SeatsController : ControllerBase
    {
        private static readonly List<Seat> Seats = // Simulated in-memory data store - TODO: Replace with a database or other persistent storage in a real application
        [
            new Seat
            {
                Id = 1,
                AuditoriumId = 1,
                Row = "A",
                Number = 1
            },
            new Seat
            {
                Id = 2,
                AuditoriumId = 1,
                Row = "A",
                Number = 2
            },
            new Seat
            {
                Id = 3,
                AuditoriumId = 1,
                Row = "A",
                Number = 3
            },
            new Seat
            {
                Id = 4,
                AuditoriumId = 1,
                Row = "B",
                Number = 1
            },
            new Seat
            {
                Id = 5,
                AuditoriumId = 1,
                Row = "B",
                Number = 2
            },
            new Seat
            {
                Id = 6,
                AuditoriumId = 1,
                Row = "B",
                Number = 3
            },
            new Seat
            {
                Id = 7,
                AuditoriumId = 2,
                Row = "A",
                Number = 1
            },
            new Seat
            {
                Id = 8,
                AuditoriumId = 2,
                Row = "A",
                Number = 2
            },
            new Seat
            {
                Id = 9,
                AuditoriumId = 2,
                Row = "A",
                Number = 3
            }
        ];

        private static readonly List<ShowSeat> ShowSeats = // Simulated in-memory data store - TODO: Replace with a database or other persistent storage in a real application
        [
            new ShowSeat
            {
                ShowId = 1,
                SeatId = 1,
                IsAvailable = true
            },
            new ShowSeat
            {
                ShowId = 1,
                SeatId = 2,
                IsAvailable = false
            },
            new ShowSeat
            {
                ShowId = 1,
                SeatId = 3,
                IsAvailable = true
            },
            new ShowSeat
            {
                ShowId = 1,
                SeatId = 4,
                IsAvailable = true
            },
            new ShowSeat
            {
                ShowId = 1,
                SeatId = 5,
                IsAvailable = false
            },
            new ShowSeat
            {
                ShowId = 1,
                SeatId = 6,
                IsAvailable = true
            },
            new ShowSeat
            {
                ShowId = 2,
                SeatId = 7,
                IsAvailable = true
            },
            new ShowSeat
            {
                ShowId = 2,
                SeatId = 8,
                IsAvailable = true
            },
            new ShowSeat
            {
                ShowId = 2,
                SeatId = 9,
                IsAvailable = false
            }
        ];

        private static readonly object SeatLock = new(); //Questo semplice lock evita che due richieste simultanee modifichino lo stesso posto nello stesso momento

        [HttpGet("auditoriums/{auditoriumId:int}/seats")]
        public ActionResult<IEnumerable<Seat>> GetSeatsByAuditorium(
            int auditoriumId)
        {
            List<Seat> auditoriumSeats = Seats
                .Where(seat => seat.AuditoriumId == auditoriumId)
                .OrderBy(seat => seat.Row)
                .ThenBy(seat => seat.Number)
                .ToList();

            if (auditoriumSeats.Count == 0)
            {
                return NotFound(new
                {
                    message = $"No seats were found for auditorium {auditoriumId}."
                });
            }

            return Ok(auditoriumSeats);
        }

        [HttpGet("shows/{showId:int}/seats")]
        public ActionResult GetSeatsByShow(int showId)
        {
            List<object> seatsForShow = ShowSeats
                .Where(showSeat => showSeat.ShowId == showId)
                .Join(
                    Seats,
                    showSeat => showSeat.SeatId,
                    seat => seat.Id,
                    (showSeat, seat) => new
                    {
                        seat.Id,
                        seat.AuditoriumId,
                        seat.Row,
                        seat.Number,
                        showSeat.IsAvailable
                    })
                .OrderBy(seat => seat.Row)
                .ThenBy(seat => seat.Number)
                .Cast<object>()
                .ToList();

            if (seatsForShow.Count == 0)
            {
                return NotFound(new
                {
                    message = $"No seats were found for show {showId}."
                });
            }

            return Ok(seatsForShow);
        }

        [HttpGet("shows/{showId:int}/available-seats")]
        public ActionResult GetAvailableSeats(int showId)
        {
            List<object> availableSeats = ShowSeats
                .Where(showSeat =>
                    showSeat.ShowId == showId &&
                    showSeat.IsAvailable)
                .Join(
                    Seats,
                    showSeat => showSeat.SeatId,
                    seat => seat.Id,
                    (showSeat, seat) => new
                    {
                        seat.Id,
                        seat.AuditoriumId,
                        seat.Row,
                        seat.Number
                    })
                .OrderBy(seat => seat.Row)
                .ThenBy(seat => seat.Number)
                .Cast<object>()
                .ToList();

            if (availableSeats.Count == 0)
            {
                return NotFound(new
                {
                    message = $"No available seats were found for show {showId}."
                });
            }

            return Ok(availableSeats);
        }

        [HttpGet("shows/{showId:int}/seats/{seatId:int}/availability")]
        public ActionResult CheckSeatAvailability(int showId, int seatId)
        {
            ShowSeat? showSeat = ShowSeats.FirstOrDefault(
                item => item.ShowId == showId &&
                        item.SeatId == seatId);

            if (showSeat is null)
            {
                return NotFound(new
                {
                    message =
                        $"Seat {seatId} was not found for show {showId}."
                });
            }

            Seat? seat = Seats.FirstOrDefault(
                item => item.Id == seatId);

            return Ok(new
            {
                showId,
                seatId,
                seat = seat is null
                    ? null
                    : $"{seat.Row}{seat.Number}",
                isAvailable = showSeat.IsAvailable
            });
        }


        // Prenotare un posto 
        [HttpPost("shows/{showId:int}/seats/{seatId:int}/reserve")]
        public ActionResult ReserveSeat(int showId, int seatId, [FromBody] ReserveSeatRequest request)
        {
            if (request.BookingId == Guid.Empty)
            {
                return BadRequest(new
                {
                    message = "A valid booking ID is required."
                });
            }

            lock (SeatLock)
            {
                ShowSeat? showSeat = ShowSeats.FirstOrDefault(
                    item => item.ShowId == showId &&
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

                Seat? seat = Seats.FirstOrDefault(
                    item => item.Id == seatId);

                return Ok(new
                {
                    message = "Seat reserved successfully.",
                    bookingId = request.BookingId,
                    showId,
                    seatId,
                    seat = seat is null
                        ? null
                        : $"{seat.Row}{seat.Number}"
                });
            }
        }


        //Disdire un posto prenotato
        [HttpDelete("shows/{showId:int}/seats/{seatId:int}/reservation")]
        public ActionResult ReleaseSeat(int showId,int seatId,[FromQuery] Guid bookingId)
        {
            if (bookingId == Guid.Empty)
            {
                return BadRequest(new
                {
                    message = "A valid booking ID is required."
                });
            }

            lock (SeatLock)
            {
                ShowSeat? showSeat = ShowSeats.FirstOrDefault(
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

                return Ok(new
                {
                    message = "Seat reservation cancelled successfully.",
                    showId,
                    seatId
                });
            }
        }

    }
}
