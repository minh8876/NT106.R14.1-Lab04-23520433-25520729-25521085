namespace CinemaBooking.Models;
public class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string MovieUrl { get; set; } = "";
    public string MovieTitle { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime ShowTime { get; set; }
    public List<string> Seats { get; set; } = new();
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
