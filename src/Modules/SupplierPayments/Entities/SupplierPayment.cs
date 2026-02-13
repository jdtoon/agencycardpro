using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Settings.Entities;

namespace AgencyCardPro.Modules.SupplierPayments.Entities;

public class SupplierPayment : IAuditableEntity
{
    public int Id { get; set; }
    
    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    
    public DateOnly PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedByUserId { get; set; }
    public string? ModifiedByUserId { get; set; }
    
    public ApplicationUser? CreatedBy { get; set; }
    
    // Navigation
    public List<SupplierPaymentAllocation> Allocations { get; set; } = new();
}

public class SupplierPaymentAllocation
{
    public int Id { get; set; }
    
    public int SupplierPaymentId { get; set; }
    public SupplierPayment? SupplierPayment { get; set; }
    
    public int BookingItemId { get; set; }
    public BookingItem? BookingItem { get; set; }
    
    public decimal Amount { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
