using BookingService.DTOs;
using System.Net;
using System.Net.Http.Json;

namespace BookingService.Services
{
    public class CinemaServiceClient
    {
        private readonly HttpClient _httpClient;

        public CinemaServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> ReserveSeatAsync(
            int showId,
            int seatId,
            Guid bookingId)
        {
            var request = new
            {
                bookingId
            };

            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(
                    $"api/shows/{showId}/seats/{seatId}/reserve",
                    request);

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            if (response.StatusCode is HttpStatusCode.NotFound
                or HttpStatusCode.Conflict
                or HttpStatusCode.BadRequest)
            {
                return false;
            }

            response.EnsureSuccessStatusCode();

            return false;
        }

        public async Task<bool> ReleaseSeatAsync(
            int showId,
            int seatId,
            Guid bookingId)
        {
            HttpResponseMessage response =
                await _httpClient.DeleteAsync(
                $"api/shows/{showId}/seats/{seatId}/reservation?bookingId={bookingId}");
                    //+ $"/reservation?bookingId={bookingId}");

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            if (response.StatusCode is HttpStatusCode.NotFound
                or HttpStatusCode.Conflict
                or HttpStatusCode.BadRequest)
            {
                return false;
            }

            response.EnsureSuccessStatusCode();

            return false;
        }

        public async Task<List<int>?> ReserveAvailableSeatsAsync(
            int showId,
            int numberOfSeats,
            Guid bookingId)
        {
            ReserveAvailableSeatsRequest request = new()
            {
                BookingId = bookingId,
                NumberOfSeats = numberOfSeats
            };

            Console.WriteLine($"BookingId inviato: {request.BookingId}");
            Console.WriteLine($"Numero posti inviato: {request.NumberOfSeats}");

            HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(
                    $"api/shows/{showId}/reserve-available-seats",
                    request);

            string responseBody =
                await response.Content.ReadAsStringAsync();

            Console.WriteLine(
                $"CinemaService response: {(int)response.StatusCode}");

            Console.WriteLine(responseBody);

            if (response.IsSuccessStatusCode)
            {
                ReserveAvailableSeatsResponse? result =
                    await response.Content
                        .ReadFromJsonAsync<ReserveAvailableSeatsResponse>();

                return result?.Seats
                    .Select(seat => seat.SeatId)
                    .ToList();
            }

            if (response.StatusCode is HttpStatusCode.NotFound
                or HttpStatusCode.Conflict
                or HttpStatusCode.BadRequest)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return null;
        }


    }

}