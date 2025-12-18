using AgencyCardPro.Modules.Bookings.Services;
using AgencyCardPro.Modules.Bookings.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Bookings.Controllers;

[Authorize]
public class BookingController : SwapController
{
    private readonly IBookingService _bookings;

    public BookingController(IBookingService bookings)
    {
        _bookings = bookings;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _bookings.GetRecentAsync();
        return SwapView("Index", items);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var booking = await _bookings.GetByIdAsync(id);
        if (booking == null) return NotFound();

        return SwapView("Details", booking);
    }

    [HttpPost]
    public async Task<IActionResult> ConvertFromQuote([FromForm] int quoteId)
    {
        var result = await _bookings.ConvertFromQuoteAsync(quoteId);
        if (!result.Success || result.Booking == null)
        {
            return SwapResponse()
                .WithErrorToast(result.ErrorMessage ?? "Unable to convert quote to booking")
                .Build();
        }

        return SwapResponse()
            .WithSuccessToast(result.AlreadyExisted ? "Booking already exists" : "Booking created")
            .WithNavigation($"/Booking/Details?id={result.Booking.Id}", target: ".main-content")
            .Build();
    }
}
