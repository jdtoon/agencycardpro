using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.Settings.Entities;

namespace AgencyCardPro.Modules.Bookings.Entities;

public enum BookingStatus
{
    Provisional,
    Confirmed,
    InProgress,
    Completed,
    Cancelled
}

public enum SupplierStatus
{
    NotRequested,
    Requested,
    Confirmed,
    Waitlisted,
    Declined,
    Cancelled
}

public class Booking : IAuditableEntity
{
    public int Id { get; set; }

    public int? QuoteId { get; set; }
    public Quote? Quote { get; set; }

    public required string BookingRef { get; set; } // BK-2025-0001
    public BookingStatus Status { get; set; } = BookingStatus.Provisional;

    // Client (required for B2B bookings)
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public string? ClientReference { get; set; }

    // Travel details
    public DateOnly? TravelStartDate { get; set; }
    public DateOnly? TravelEndDate { get; set; }
    public int Pax { get; set; } = 1;

    // Guest details
    public string? LeadGuestName { get; set; }
    public string? LeadGuestNationality { get; set; }

    // Financials (initially derived later)
    public decimal TotalCost { get; set; }
    public decimal TotalSelling { get; set; }
    public decimal TotalProfit { get; set; }
    public string CostCurrencyCode { get; set; } = "USD";
    public string SellingCurrencyCode { get; set; } = "USD";

    // Notes
    public string? InternalNotes { get; set; }
    public string? SpecialRequests { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    // Audit
    public string? CreatedByUserId { get; set; }
    public string? ModifiedByUserId { get; set; }

    // Navigation
    public List<BookingItem> Items { get; set; } = new();
    public List<RoomingListEntry> RoomingListEntries { get; set; } = new();

    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}

public class BookingItem
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }

    // Links back to source data when possible
    public int? RateCardId { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public string ServiceName { get; set; } = "";
    public string ServiceType { get; set; } = "";
    public string? Description { get; set; }

    public DateOnly? ServiceDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int? Nights { get; set; }

    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public string CostCurrencyCode { get; set; } = "USD";

    public int Quantity { get; set; } = 1;
    public int Pax { get; set; } = 1;

    public SupplierStatus SupplierStatus { get; set; } = SupplierStatus.NotRequested;
    public DateTime? RequestedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public string? SupplierReference { get; set; }
    public string? SupplierNotes { get; set; }

    public bool VoucherSent { get; set; }
    public DateTime? VoucherSentAt { get; set; }

    public bool VoucherGenerated { get; set; }
    public DateTime? VoucherGeneratedAt { get; set; }
    public string? VoucherNumber { get; set; }

    public bool PaidToSupplier { get; set; }
    public DateTime? PaidToSupplierAt { get; set; }
}
