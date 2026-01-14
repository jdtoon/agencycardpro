using AgencyCardPro.Modules.Bookings.Services;

namespace AgencyCardPro.Modules.Bookings;

/// <summary>
/// Module registration for Bookings functionality.
/// Handles: Quote -> Booking conversion and operational booking tracking.
/// </summary>
public static class BookingsModule
{
    public static IServiceCollection AddBookingsModule(this IServiceCollection services)
    {
        services.AddScoped<IBookingNumberingService, BookingNumberingService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IBookingVoucherPdfService, BookingVoucherPdfService>();
        services.AddScoped<IBookingPaymentsService, BookingPaymentsService>();
        services.AddScoped<IRoomingListService, RoomingListService>();
        services.AddScoped<ISupplierPaymentsService, SupplierPaymentsService>();
        return services;
    }
}
