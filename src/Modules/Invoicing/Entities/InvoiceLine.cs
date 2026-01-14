using System.ComponentModel.DataAnnotations;

namespace AgencyCardPro.Modules.Invoicing.Entities;

public class InvoiceLine
{
    public int Id { get; set; }

    public int InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }

    // Optional link back to source booking item if generated automatically
    public int? BookingItemId { get; set; }
}
