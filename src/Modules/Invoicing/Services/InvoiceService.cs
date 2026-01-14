using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Invoicing.Entities;
using AgencyCardPro.Modules.Invoicing.Services.Pdf;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace AgencyCardPro.Modules.Invoicing.Services;

public class InvoiceService : IInvoiceService
{
    private readonly AppDbContext _db;
    private readonly IInvoiceNumberingService _numberingService;
    private readonly IInvoicePdfComposer _pdfComposer;

    public InvoiceService(
        AppDbContext db,
        IInvoiceNumberingService numberingService,
        IInvoicePdfComposer pdfComposer)
    {
        _db = db;
        _numberingService = numberingService;
        _pdfComposer = pdfComposer;
    }

    public async Task<Invoice> CreateFromBookingAsync(int bookingId, InvoiceType type, string userId)
    {
        var booking = await _db.Bookings
            .Include(b => b.Items)
            .Include(b => b.Client)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null) throw new InvalidOperationException("Booking not found");

        var invoice = new Invoice
        {
            BookingId = bookingId,
            InvoiceNumber = await _numberingService.AllocateNextNumberAsync(),
            Type = type,
            Status = InvoiceStatus.Draft,
            IssueDate = DateOnly.FromDateTime(DateTime.UtcNow),
            DueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)), // Default 7 days
            CurrencyCode = booking.SellingCurrencyCode,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        // If credit terms exist, adjust due date
        if (booking.Client != null && booking.Client.CreditTermDays.HasValue)
        {
            invoice.DueDate = invoice.IssueDate.AddDays(booking.Client.CreditTermDays.Value);
        }

        // Create lines from booking items
        foreach (var item in booking.Items)
        {
            var line = new InvoiceLine
            {
                Description = string.IsNullOrWhiteSpace(item.Description) 
                    ? item.ServiceName 
                    : $"{item.ServiceName} - {item.Description}",
                Quantity = item.Quantity > 0 ? item.Quantity : 1,
                UnitPrice = item.SellingPrice,
                LineTotal = item.SellingPrice * (item.Quantity > 0 ? item.Quantity : 1),
                BookingItemId = item.Id
            };
            invoice.Lines.Add(line);
        }

        // Calculate totals
        invoice.Subtotal = invoice.Lines.Sum(l => l.LineTotal);
        invoice.TaxAmount = 0; // MVP: No tax logic yet
        invoice.Total = invoice.Subtotal + invoice.TaxAmount;

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();

        return invoice;
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        return await _db.Invoices
            .Include(i => i.Lines)
            .Include(i => i.Booking)
                .ThenInclude(b => b!.Client)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<Invoice>> GetByBookingIdAsync(int bookingId)
    {
        return await _db.Invoices
            .Where(i => i.BookingId == bookingId)
            .OrderByDescending(i => i.IssueDate)
            .ToListAsync();
    }

    public async Task<Invoice> IssueInvoiceAsync(int id, string userId)
    {
        var invoice = await GetByIdAsync(id);
        if (invoice == null) throw new InvalidOperationException("Invoice not found");

        if (invoice.Status != InvoiceStatus.Draft)
            throw new InvalidOperationException("Only draft invoices can be issued");

        invoice.Status = InvoiceStatus.Issued;
        invoice.IssueDate = DateOnly.FromDateTime(DateTime.UtcNow);
        
        await _db.SaveChangesAsync();
        return invoice;
    }

    public async Task<byte[]> GeneratePdfAsync(int id)
    {
        var invoice = await GetByIdAsync(id);
        if (invoice == null) throw new InvalidOperationException("Invoice not found");

        var agencySettings = await _db.AgencySettings.FirstOrDefaultAsync();

        var viewModel = new InvoicePdfViewModel(
            invoice,
            ClientName: invoice.Booking?.Client?.Name ?? "Client",
            ClientAddress: invoice.Booking?.Client?.Address ?? "",
            AgencyName: agencySettings?.AgencyName ?? "Agency",
            AgencyAddress: agencySettings?.Address ?? "Address",
            AgencyLogoPath: "" // Add logic if logo path exists in settings
        );

        var document = _pdfComposer.Compose(viewModel);
        return document.GeneratePdf();
    }
}
