using BusBookingSite.Models;
using Microsoft.EntityFrameworkCore;

namespace BusBookingSite.Data;

public class BusBookingDbContext : DbContext
{
    public BusBookingDbContext(DbContextOptions<BusBookingDbContext> options) : base(options)
    {
    }

    public DbSet<Reservation> Reservations => Set<Reservation>();
}
