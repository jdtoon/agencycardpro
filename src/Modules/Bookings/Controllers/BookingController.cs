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
    public IActionResult Index()
    {
        // Phase 1 will expand this into a real list.
        return SwapView("Index");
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
        try
        {
            var booking = await _bookings.CreateFromQuoteAsync(quoteId);

            return SwapResponse()
                .WithSuccessToast("Booking created")
                .WithNavigation($"/Booking/Details?id={booking.Id}", target: ".main-content")
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast(ex.Message).Build();
        }
    }
}
