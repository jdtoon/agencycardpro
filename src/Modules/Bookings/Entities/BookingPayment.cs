using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth.Entities;

namespace AgencyCardPro.Modules.Bookings.Entities;

public enum PaymentType
{
    Deposit,
    PartPayment,
    Balance,
    Full,
    Refund
}

public enum PaymentMethod
{
    BankTransfer,
    Card,
    Cash,
    Other
}

/// <summary>
/// Tracks payments received from clients against bookings.
/// Supports deposits, partial payments, and refunds with audit trail.
/// </summary>
public class BookingPayment : IAuditableEntity
{
    public int Id { get; set; }

    /// <summary>
    /// Booking this payment belongs to
    /// </summary>
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }

    /// <summary>
    /// Type of payment (deposit, part payment, balance, full, refund)
    /// </summary>
    public PaymentType Type { get; set; }

    /// <summary>
    /// Method used for payment (bank transfer, card, cash, other)
    /// </summary>
    public PaymentMethod Method { get; set; }

    /// <summary>
    /// Amount received (or refunded if negative/refund type)
    /// Stored in the booking's selling currency
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Currency code - must match booking's SellingCurrencyCode
    /// </summary>
    public required string CurrencyCode { get; set; }

    /// <summary>
    /// Date payment was received
    /// </summary>
    public DateOnly PaymentDate { get; set; }

    /// <summary>
    /// Bank reference or receipt ID
    /// </summary>
    public string? Reference { get; set; }

    /// <summary>
    /// Additional notes about this payment
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Void tracking - payments are NEVER hard deleted
    /// </summary>
    public bool IsVoided { get; set; } = false;
    public DateTime? VoidedAt { get; set; }
    public string? VoidedReason { get; set; }

    // Audit fields (from IAuditableEntity)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedByUserId { get; set; }
    public string? ModifiedByUserId { get; set; }

    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}
