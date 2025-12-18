using AgencyCardPro.Modules.Bookings.Services;
using AgencyCardPro.Modules.Bookings.Views;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Bookings.Events;

public class BookingEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(BookingEvents.Booking.Created);

        events.When(BookingEvents.Bookingitem.Status.Changed)
            .RefreshPartialAsync(BookingElements.BookingHeader, BookingViews.Partials.BookingHeader,
                async ctx =>
                {
                    var bookingId = GetBookingId(ctx);
                    if (bookingId == null) return null;

                    var service = ctx.RequestServices.GetRequiredService<IBookingService>();
                    return await service.GetByIdAsync(bookingId.Value);
                })
            .RefreshPartialAsync(BookingElements.BookingItems, BookingViews.Partials.BookingItems,
                async ctx =>
                {
                    var bookingId = GetBookingId(ctx);
                    if (bookingId == null) return null;

                    var service = ctx.RequestServices.GetRequiredService<IBookingService>();
                    return await service.GetByIdAsync(bookingId.Value);
                });
    }

    private static int? GetBookingId(HttpContext ctx)
    {
        if (ctx.Items.TryGetValue("bookingId", out var itemId))
        {
            if (itemId is int id) return id;
            if (int.TryParse(itemId?.ToString(), out var parsedId)) return parsedId;
        }

        if (ctx.Request.RouteValues.TryGetValue("id", out var routeId))
        {
            if (routeId is int id) return id;
            if (int.TryParse(routeId?.ToString(), out var parsedId)) return parsedId;
        }

        if (ctx.Request.Query.TryGetValue("id", out var queryId))
        {
            if (int.TryParse(queryId.ToString(), out var parsedId)) return parsedId;
        }

        return null;
    }
}
