using AgencyCardPro.Modules.Invoicing.Entities;

namespace AgencyCardPro.Modules.Invoicing.Services;

public interface IInvoiceService
{
    Task<Invoice> CreateFromBookingAsync(int bookingId, InvoiceType type, string userId);
    Task<Invoice?> GetByIdAsync(int id);
    Task<List<Invoice>> GetByBookingIdAsync(int bookingId);
    Task<Invoice> IssueInvoiceAsync(int id, string userId);
    Task<byte[]> GeneratePdfAsync(int id);
}
