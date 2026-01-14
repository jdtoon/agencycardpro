namespace AgencyCardPro.Modules.Invoicing.Services;

public interface IInvoiceNumberingService
{
    Task<string> AllocateNextNumberAsync();
}

public class InvoiceNumberingService : IInvoiceNumberingService
{
    private readonly AgencyCardPro.Data.AppDbContext _db;

    public InvoiceNumberingService(AgencyCardPro.Data.AppDbContext db)
    {
        _db = db;
    }

    public async Task<string> AllocateNextNumberAsync()
    {
        // Simple generic implementation: INV-{Year}-{Sequence}
        var year = DateTime.UtcNow.Year;
        var prefix = $"INV-{year}-";
        
        // Find highest number for this year
        var lastInvoice = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(
            System.Linq.Queryable.OrderByDescending(
                System.Linq.Queryable.Where(
                    _db.Invoices, 
                    i => i.InvoiceNumber.StartsWith(prefix)
                ), 
                i => i.InvoiceNumber
            )
        );

        int nextSequence = 1;
        if (lastInvoice != null)
        {
            var parts = lastInvoice.InvoiceNumber.Split('-');
            if (parts.Length == 3 && int.TryParse(parts[2], out var currentSeq))
            {
                nextSequence = currentSeq + 1;
            }
        }

        return $"{prefix}{nextSequence:D4}";
    }
}
