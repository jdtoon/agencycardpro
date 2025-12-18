using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.Bookings.Events;

[SwapEventSource]
public static partial class BookingEvents
{
    public const string Booking_Created = "booking.created";
}
