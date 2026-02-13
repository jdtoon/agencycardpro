using AgencyCardPro.Modules.SupplierPayments.Entities;

namespace AgencyCardPro.Modules.SupplierPayments.Services;

public interface ISupplierPaymentsService
{
    Task<List<SupplierOutstandingDto>> GetOutstandingBySuppliersAsync();
    Task<SupplierPayableDetailDto?> GetSupplierPayableDetailAsync(int supplierId);
    Task<SupplierPayment> RecordPaymentAsync(RecordSupplierPaymentDto dto);
    Task<SupplierBalanceDto> ComputeSupplierBalanceAsync(int supplierId);
}

public record SupplierOutstandingDto
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
    public decimal TotalOwed { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal Outstanding { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public int UnpaidItemsCount { get; set; }
}

public record SupplierPayableDetailDto
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
    public List<BookingItemPayableDto> Items { get; set; } = new();
    public List<SupplierPaymentDto> Payments { get; set; } = new();
    public decimal TotalOwed { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal Outstanding { get; set; }
    public string CurrencyCode { get; set; } = "USD";
}

public record BookingItemPayableDto
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public string BookingRef { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public DateOnly? ServiceDate { get; set; }
    public decimal CostPrice { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public decimal AllocatedAmount { get; set; }
    public decimal Outstanding { get; set; }
    public bool IsPaid { get; set; }
}

public record SupplierPaymentDto
{
    public int Id { get; set; }
    public DateOnly PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public List<AllocationDto> Allocations { get; set; } = new();
}

public record AllocationDto
{
    public int BookingItemId { get; set; }
    public string ServiceName { get; set; } = "";
    public decimal Amount { get; set; }
}

public record RecordSupplierPaymentDto
{
    public int SupplierId { get; set; }
    public DateOnly PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public List<PaymentAllocationDto> Allocations { get; set; } = new();
}

public record PaymentAllocationDto
{
    public int BookingItemId { get; set; }
    public decimal Amount { get; set; }
}

public record SupplierBalanceDto
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = "";
    public decimal TotalOwed { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal Outstanding { get; set; }
    public string CurrencyCode { get; set; } = "USD";
}
