using BusBookingSite.Data;
using BusBookingSite.Models;

namespace BusBookingSite.Services;

public class BusSeatService
{
    private readonly BusBookingDbContext _context;

    public BusSeatService(BusBookingDbContext context)
    {
        _context = context;
    }

    public IReadOnlyList<int> GetAvailableSeats(int totalSeats)
    {
        var reservedSeats = _context.Reservations
            .Select(r => r.SeatNumber)
            .ToHashSet();

        return Enumerable.Range(1, totalSeats)
            .Where(seat => !reservedSeats.Contains(seat))
            .ToList();
    }

    public bool ReserveSeat(int seatNumber)
    {
        return ReserveSeat(seatNumber, "Guest", "No contact provided");
    }

    public bool ReserveSeat(int seatNumber, string passengerName, string contactInfo)
    {
        if (seatNumber < 1 || _context.Reservations.Any(r => r.SeatNumber == seatNumber))
        {
            return false;
        }

        _context.Reservations.Add(new Reservation
        {
            SeatNumber = seatNumber,
            PassengerName = passengerName,
            ContactInfo = contactInfo
        });
        _context.SaveChanges();
        return true;
    }
}
