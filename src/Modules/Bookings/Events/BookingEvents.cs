using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.Bookings.Events;

[SwapEventSource]
public static partial class BookingEvents
{
    public const string Booking_Created = "booking.created";

    // Booking item supplier workflow
    public const string Bookingitem_Status_Changed = "bookingitem.status.changed";
    
    // Payment tracking (Phase 3A)
    public const string Booking_Payment_Changed = "booking.payment.changed";
    
    // Rooming list (Phase 5)
    public const string Booking_Roominglist_Changed = "booking.roominglist.changed";
}
