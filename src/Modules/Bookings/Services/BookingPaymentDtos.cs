using System.ComponentModel.DataAnnotations;
using AgencyCardPro.Modules.Bookings.Entities;

namespace AgencyCardPro.Modules.Bookings.Services;

/// <summary>
/// DTO for displaying a payment in the list
/// </summary>
public class BookingPaymentDto
{
    public int Id { get; set; }
    public PaymentType Type { get; set; }
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "";
    public DateOnly PaymentDate { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public bool IsVoided { get; set; }
    public DateTime? VoidedAt { get; set; }
    public string? VoidedReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedByUserName { get; set; }
}

/// <summary>
/// DTO for adding a new payment
/// </summary>
public class AddPaymentDto
{
    [Required(ErrorMessage = "Payment type is required")]
    public PaymentType Type { get; set; } = PaymentType.Deposit;

    [Required(ErrorMessage = "Payment method is required")]
    public PaymentMethod Method { get; set; } = PaymentMethod.BankTransfer;

    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Payment date is required")]
    public DateOnly PaymentDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [MaxLength(100, ErrorMessage = "Reference must be 100 characters or less")]
    public string? Reference { get; set; }

    [MaxLength(500, ErrorMessage = "Notes must be 500 characters or less")]
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for payment totals (paid and outstanding)
/// </summary>
public class PaymentTotalsDto
{
    public decimal TotalPaid { get; set; }
    public decimal TotalOutstanding { get; set; }
    public decimal BookingTotal { get; set; }
    public string CurrencyCode { get; set; } = "";
}
