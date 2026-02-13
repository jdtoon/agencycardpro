using AgencyCardPro.Modules.Bookings.Events;
using AgencyCardPro.Modules.Bookings.Services;

namespace AgencyCardPro.Modules.Bookings;

/// <summary>
/// Module registration for Bookings functionality.
/// Handles: Quote -> Booking conversion and operational booking tracking.
/// </summary>
public static class BookingsModule
{
    public static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(BookingEventConfig) };

    public static IServiceCollection AddBookingsModule(this IServiceCollection services)
    {
        services.AddScoped<IBookingNumberingService, BookingNumberingService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IBookingVoucherPdfService, BookingVoucherPdfService>();
        services.AddScoped<IBookingPaymentsService, BookingPaymentsService>();
        services.AddScoped<IRoomingListService, RoomingListService>();
        return services;
    }
}
