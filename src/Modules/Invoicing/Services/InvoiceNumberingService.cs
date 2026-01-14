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
        var settings = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(_db.AgencySettings);
        
        // Use domain logic in AgencySettings to generate next number
        // Check for null settings in case seeding hasn't run (fallback)
        if (settings == null)
        {
             // Fallback for completely uninitialized system
             return $"INV-{DateTime.UtcNow.Year}-{DateTime.UtcNow.Ticks % 10000:0000}";
        }
        
        var nextNumber = settings.GenerateNextInvoiceReference();
        
        // Save the updated sequence back to the database
        await _db.SaveChangesAsync(); // Saves the AgencySettings update
        
        return nextNumber;
    }
}
