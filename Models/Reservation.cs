namespace BusBookingSite.Models;

public class Reservation
{
    public int Id { get; set; }
    public int SeatNumber { get; set; }
    public string PassengerName { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public DateTime BookedAt { get; set; } = DateTime.UtcNow;
}
