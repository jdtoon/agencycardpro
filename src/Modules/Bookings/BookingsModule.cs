using AgencyCardPro.Modules.Bookings.Events;
using AgencyCardPro.Modules.Bookings.Services;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.Bookings;

/// <summary>
/// Module registration for Bookings functionality.
/// Handles: Quote -> Booking conversion and operational booking tracking.
/// </summary>
public static class BookingsModule
{
    public static ModuleManifest Manifest => new(
        "Bookings",
        (services, _, _) => services.AddBookingsModule(),
        GetSwapEventConfigurations(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Booking"] = ("Bookings", null)
        };

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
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
