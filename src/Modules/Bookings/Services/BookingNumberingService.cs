using AgencyCardPro.Data;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Bookings.Services;

public interface IBookingNumberingService
{
    Task<string> GenerateNextReferenceAsync();
}

public class BookingNumberingService : IBookingNumberingService
{
    private readonly AppDbContext _db;

    public BookingNumberingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<string> GenerateNextReferenceAsync()
    {
        var year = DateTime.UtcNow.Year;
        var prefix = $"BK-{year}-";

        // Find max numeric suffix for current year.
        var max = await _db.Bookings
            .Where(b => b.BookingRef.StartsWith(prefix))
            .Select(b => b.BookingRef)
            .ToListAsync();

        var maxNum = 0;
        foreach (var r in max)
        {
            var suffix = r.Substring(prefix.Length);
            if (int.TryParse(suffix, out var n) && n > maxNum)
            {
                maxNum = n;
            }
        }

        var next = maxNum + 1;
        return $"{prefix}{next:0000}";
    }
}
