using CinemaBooking.Models;
namespace CinemaBooking.Services;
public class BookingService
{
    public const decimal TicketPrice = 60000m; // Giá giả lập, không phải giá Beta Cinemas.
    public async Task<HashSet<string>> ReservedAsync(string movieUrl, DateTime showTime)
    {
        var bookings = await Storage.ReadAsync(Storage.BookingsPath, new List<Booking>());
        return bookings.Where(b => b.MovieUrl == movieUrl && b.ShowTime == showTime)
            .SelectMany(b => b.Seats).ToHashSet(StringComparer.OrdinalIgnoreCase);
    }
    public async Task SaveAsync(Booking booking)
    {
        var bookings = await Storage.ReadAsync(Storage.BookingsPath, new List<Booking>());
        if (bookings.Any(b => b.MovieUrl == booking.MovieUrl && b.ShowTime == booking.ShowTime && b.Seats.Intersect(booking.Seats).Any()))
            throw new InvalidOperationException("Một số ghế đã được đặt. Hãy tải lại sơ đồ ghế.");
        bookings.Add(booking);
        await Storage.SaveAsync(Storage.BookingsPath, bookings);
    }
}
