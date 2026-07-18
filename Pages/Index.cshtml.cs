using BusBookingSite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BusBookingSite.Pages;

public class IndexModel : PageModel
{
    private readonly BusSeatService _seatService;

    public IndexModel(BusSeatService seatService)
    {
        _seatService = seatService;
    }

    [BindProperty]
    [Required(ErrorMessage = "Please enter the passenger name.")]
    public string PassengerName { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Please enter contact information.")]
    public string ContactInfo { get; set; } = string.Empty;

    [BindProperty]
    [Required]
    public int SeatNumber { get; set; }

    public IReadOnlyList<int> AvailableSeats { get; private set; } = Array.Empty<int>();
    public string Message { get; private set; } = string.Empty;
    public bool Success { get; private set; }

    public void OnGet()
    {
        RefreshSeats();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            RefreshSeats();
            return Page();
        }

        var reserved = _seatService.ReserveSeat(SeatNumber, PassengerName, ContactInfo);
        if (reserved)
        {
            Success = true;
            Message = $"Seat {SeatNumber} reserved for {PassengerName}.";
        }
        else
        {
            Success = false;
            Message = "That seat is not available. Please choose another one.";
        }

        RefreshSeats();
        return Page();
    }

    private void RefreshSeats()
    {
        AvailableSeats = _seatService.GetAvailableSeats(10);
    }
}
