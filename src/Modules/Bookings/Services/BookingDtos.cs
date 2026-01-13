using AgencyCardPro.Modules.Bookings.Entities;

namespace AgencyCardPro.Modules.Bookings.Services;

public class BookingConversionResult
{
    public bool Success { get; private set; }
    public BookingListItemDto? Booking { get; private set; }
    public string? ErrorMessage { get; private set; }
    public bool AlreadyExisted { get; private set; }

    public static BookingConversionResult Fail(string message)
        => new() { Success = false, ErrorMessage = message };

    public static BookingConversionResult Ok(BookingListItemDto booking, bool alreadyExisted)
        => new() { Success = true, Booking = booking, AlreadyExisted = alreadyExisted };
}

public class BookingItemStatusUpdateResult
{
    public bool Success { get; private set; }
    public string? ErrorMessage { get; private set; }
    public SupplierStatus? NewStatus { get; private set; }

    public static BookingItemStatusUpdateResult Fail(string message)
        => new() { Success = false, ErrorMessage = message };

    public static BookingItemStatusUpdateResult Ok(SupplierStatus newStatus)
        => new() { Success = true, NewStatus = newStatus };
}

public class BookingItemActionResult
{
    public bool Success { get; private set; }
    public string? ErrorMessage { get; private set; }

    public static BookingItemActionResult Fail(string message)
        => new() { Success = false, ErrorMessage = message };

    public static BookingItemActionResult Ok()
        => new() { Success = true };
}

public class BookingHeaderDto
{
    public Booking Booking { get; set; } = null!;
    public PaymentTotalsDto? PaymentTotals { get; set; }
}

public class BookingListItemDto
{
    public int Id { get; set; }
    public string BookingRef { get; set; } = "";
    public string ClientName { get; set; } = "";
    public string Status { get; set; } = "";
    public int? QuoteId { get; set; }
    public DateOnly? TravelStartDate { get; set; }
    public DateOnly? TravelEndDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
