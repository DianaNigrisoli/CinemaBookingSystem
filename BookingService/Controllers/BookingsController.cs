using BookingService.Data;
using BookingService.Models;
using BookingService.Services;
using BookingService.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Controllers
{
    /// <summary>
    /// Provides APIs to retrieve and manage cinema bookings.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly BookingDbContext _context;

        private readonly CinemaServiceClient _cinemaServiceClient;

        public BookingsController(BookingDbContext context, CinemaServiceClient cinemaServiceClient)
        {
            _context = context;
            _cinemaServiceClient = cinemaServiceClient;
        }

        /// <summary>
        /// Returns all bookings together with their booked seats.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
        {
            List<Booking> bookings = await _context.Bookings
                .AsNoTracking()
                .Include(booking => booking.BookingItems)
                .OrderByDescending(booking => booking.BookingDate)
                .ToListAsync();

            return Ok(bookings);
        }

        /// <summary>
        /// Returns a booking by its identifier.
        /// </summary>
        [HttpGet("{bookingId:guid}")]
        public async Task<ActionResult<Booking>> GetBookingById(
            Guid bookingId)
        {
            Booking? booking = await _context.Bookings
                .AsNoTracking()
                .Include(booking => booking.BookingItems)
                .FirstOrDefaultAsync(
                    booking => booking.BookingId == bookingId);

            if (booking is null)
            {
                return NotFound(new
                {
                    message =
                        $"Booking with ID {bookingId} was not found."
                });
            }

            return Ok(booking);
        }



        /// <summary>
        /// To avoid leaving seats reserved when a booking fails, this method releases any seats that were previously reserved.
        /// </summary>
        private async Task ReleasePreviouslyReservedSeats(
        IEnumerable<BookingItem> reservedItems,
        Guid bookingId)
        {
            foreach (BookingItem item in reservedItems)
            {
                await _cinemaServiceClient.ReleaseSeatAsync(
                    item.ShowId,
                    item.SeatId,
                    bookingId);
            }
        }


        private static void AddBookingItem(
        Booking booking,
        List<BookingItem> reservedItems,
        int showId,
        int seatId)
        {
            BookingItem bookingItem = new()
            {
                BookingId = booking.BookingId,
                ShowId = showId,
                SeatId = seatId
            };

            reservedItems.Add(bookingItem);
            booking.BookingItems.Add(bookingItem);
        }




        /// <summary>
        /// Creates a new booking with the specified selections.
        /// </summary>        
        [HttpPost]
        public async Task<ActionResult<Booking>> CreateBooking(
        [FromBody] CreateBookingRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ClientName))
            {
                return BadRequest(new
                {
                    message = "Client name is required."
                });
            }

            if (request.Selections.Count == 0)
            {
                return BadRequest(new
                {
                    message = "At least one booking selection is required."
                });
            }

            foreach (BookingSelectionRequest selection in request.Selections)
            {
                bool hasSeatIds =
                    selection.SeatIds is not null &&
                    selection.SeatIds.Count > 0;

                bool hasNumberOfSeats =
                    selection.NumberOfSeats.HasValue &&
                    selection.NumberOfSeats.Value > 0;

                if (hasSeatIds == hasNumberOfSeats)
                {
                    return BadRequest(new
                    {
                        message =
                            "Each selection must contain either SeatIds or " +
                            "NumberOfSeats, but not both."
                    });
                }
            }

            Booking booking = new()
            {
                ClientName = request.ClientName.Trim()
            };

            List<BookingItem> reservedItems = new();

            foreach (BookingSelectionRequest selection in request.Selections)
            {
                if (selection.SeatIds is not null &&
                    selection.SeatIds.Count > 0)
                {
                    foreach (int seatId in selection.SeatIds)
                    {
                        bool reserved =
                            await _cinemaServiceClient.ReserveSeatAsync(
                                selection.ShowId,
                                seatId,
                                booking.BookingId);

                        if (!reserved)
                        {
                            await ReleasePreviouslyReservedSeats(
                                reservedItems,
                                booking.BookingId);

                            return Conflict(new
                            {
                                message =
                                    $"Seat {seatId} for show {selection.ShowId} " +
                                    "could not be reserved."
                            });
                        }

                        AddBookingItem(
                            booking,
                            reservedItems,
                            selection.ShowId,
                            seatId);
                    }
                }
                else
                {
                    List<int>? reservedSeatIds =
                        await _cinemaServiceClient.ReserveAvailableSeatsAsync(
                            selection.ShowId,
                            selection.NumberOfSeats!.Value,
                            booking.BookingId);

                    if (reservedSeatIds is null ||
                        reservedSeatIds.Count != selection.NumberOfSeats.Value)
                    {
                        await ReleasePreviouslyReservedSeats(
                            reservedItems,
                            booking.BookingId);

                        return Conflict(new
                        {
                            message =
                                $"Could not reserve {selection.NumberOfSeats.Value} " +
                                $"available seats for show {selection.ShowId}."
                        });
                    }

                    foreach (int seatId in reservedSeatIds)
                    {
                        AddBookingItem(
                            booking,
                            reservedItems,
                            selection.ShowId,
                            seatId);
                    }
                }
            }

            _context.Bookings.Add(booking);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                await ReleasePreviouslyReservedSeats(
                    reservedItems,
                    booking.BookingId);

                throw;
            }

            return CreatedAtAction(
                nameof(GetBookingById),
                new
                {
                    bookingId = booking.BookingId
                },
                booking);
        }



        /// <summary>
        /// Delete a booking with the bookingId.
        /// </summary> 
        [HttpDelete("{bookingId:guid}")]
        public async Task<ActionResult> DeleteBooking(Guid bookingId)
        {
            Booking? booking = await _context.Bookings
                .Include(b => b.BookingItems)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking is null)
            {
                return NotFound(new
                {
                    message = $"Booking with ID {bookingId} was not found."
                });
            }

            foreach (BookingItem item in booking.BookingItems)
            {
                bool released = await _cinemaServiceClient.ReleaseSeatAsync(
                    item.ShowId,
                    item.SeatId,
                    bookingId);

                if (!released)
                {
                    return Conflict(new
                    {
                        message = $"Could not release seat {item.SeatId} for show {item.ShowId}."
                    });
                }
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Booking {bookingId} deleted successfully."
            });
        }
    }
}