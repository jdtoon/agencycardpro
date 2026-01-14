using System.ComponentModel.DataAnnotations;
using AgencyCardPro.Modules.Bookings.Entities;

namespace AgencyCardPro.Modules.Invoicing.Entities;

public enum InvoiceType
{
    Proforma,
    Deposit,
    Balance,
    Full,
    CreditNote
}

public enum InvoiceStatus
{
    Draft,
    Issued,
    Paid,
    Voided
}

public class Invoice
{
    public int Id { get; set; }

    public int BookingId { get; set; }
    public Booking? Booking { get; set; }

    [Required]
    [MaxLength(50)]
    public string InvoiceNumber { get; set; } = string.Empty;

    public InvoiceType Type { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;

    public DateOnly IssueDate { get; set; }
    public DateOnly DueDate { get; set; }

    [MaxLength(3)]
    public string CurrencyCode { get; set; } = "USD";

    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Simple user tracking string is sufficient for MVP
    public string? CreatedBy { get; set; }

    public List<InvoiceLine> Lines { get; set; } = new();
}
