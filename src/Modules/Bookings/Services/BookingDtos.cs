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

public class CreateBookingDto
{
    public int ClientId { get; set; }
    public DateOnly? TravelStartDate { get; set; }
    public DateOnly? TravelEndDate { get; set; }
    public int Pax { get; set; } = 1;
    public string? LeadGuestName { get; set; }
    public string? LeadGuestNationality { get; set; }
    public string? ClientReference { get; set; }
    public string? InternalNotes { get; set; }
    public string? SpecialRequests { get; set; }
}

public class UpdateBookingDto
{
    public int ClientId { get; set; }
    public BookingStatus Status { get; set; }
    public DateOnly? TravelStartDate { get; set; }
    public DateOnly? TravelEndDate { get; set; }
    public int Pax { get; set; }
    public string? LeadGuestName { get; set; }
    public string? LeadGuestNationality { get; set; }
    public string? ClientReference { get; set; }
    public string? InternalNotes { get; set; }
    public string? SpecialRequests { get; set; }
}

public class AddBookingItemDto
{
    public string ServiceType { get; set; } = "Other";
    public string ServiceName { get; set; } = "";
    public string? Description { get; set; }
    public int? SupplierId { get; set; }
    public DateOnly? ServiceDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? Nights { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public int Pax { get; set; } = 1;
    public string? SupplierReference { get; set; }
    public string? SupplierNotes { get; set; }
}

public class UpdateBookingItemDto
{
    public string ServiceName { get; set; } = "";
    public string? Description { get; set; }
    public int? SupplierId { get; set; }
    public DateOnly? ServiceDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? Nights { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public int Quantity { get; set; } = 1;
    public int Pax { get; set; } = 1;
    public string? SupplierReference { get; set; }
    public string? SupplierNotes { get; set; }
}
