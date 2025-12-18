using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Bookings.Services;

public interface IBookingService
{
    Task<Booking> CreateFromQuoteAsync(int quoteId);
    Task<Booking?> GetByIdAsync(int id);
}

public class BookingService : IBookingService
{
    private readonly AppDbContext _db;
    private readonly IBookingNumberingService _numbering;

    public BookingService(AppDbContext db, IBookingNumberingService numbering)
    {
        _db = db;
        _numbering = numbering;
    }

    public async Task<Booking> CreateFromQuoteAsync(int quoteId)
    {
        var quote = await _db.Quotes
            .Include(q => q.QuoteRateCards)
            .ThenInclude(qrc => qrc.RateCard)
                .ThenInclude(rc => rc!.InventoryItem)
                    .ThenInclude(ii => ii!.SupplierEntity)
            .FirstOrDefaultAsync(q => q.Id == quoteId);

        if (quote == null)
        {
            throw new InvalidOperationException($"Quote {quoteId} not found");
        }

        if (!quote.ClientId.HasValue)
        {
            throw new InvalidOperationException("Quote must be linked to a client before converting to a booking");
        }

        // Prevent duplicate booking conversion for the same quote.
        var existing = await _db.Bookings.FirstOrDefaultAsync(b => b.QuoteId == quoteId);
        if (existing != null)
        {
            return existing;
        }

        var bookingRef = await _numbering.GenerateNextReferenceAsync();

        var booking = new Booking
        {
            QuoteId = quote.Id,
            BookingRef = bookingRef,
            Status = BookingStatus.Provisional,
            ClientId = quote.ClientId.Value,
            TravelStartDate = quote.TravelStartDate,
            TravelEndDate = quote.TravelEndDate,
            SellingCurrencyCode = quote.OutputCurrency,
            CostCurrencyCode = quote.OutputCurrency
        };

        // Create one booking item per selected rate card (placeholder mapping).
        foreach (var qrc in quote.QuoteRateCards.OrderBy(x => x.SortOrder))
        {
            var rc = qrc.RateCard;
            var inv = rc?.InventoryItem;

            var start = quote.TravelStartDate;
            var end = quote.TravelEndDate;

            int? nights = null;
            if (start.HasValue && end.HasValue)
            {
                var diff = end.Value.ToDateTime(TimeOnly.MinValue) - start.Value.ToDateTime(TimeOnly.MinValue);
                nights = (int)Math.Max(0, diff.TotalDays);
            }

            booking.Items.Add(new BookingItem
            {
                RateCardId = rc?.Id,
                SupplierId = inv?.SupplierId,
                ServiceName = inv?.Name ?? rc?.Name ?? "Service",
                ServiceType = inv?.Type.ToString() ?? "Other",
                ServiceDate = start,
                EndDate = inv?.Type == Modules.Inventory.Entities.InventoryType.Hotel ? end : null,
                Nights = inv?.Type == Modules.Inventory.Entities.InventoryType.Hotel ? nights : null,
                CostCurrencyCode = quote.OutputCurrency,
                CostPrice = 0,
                SellingPrice = 0,
                SupplierStatus = SupplierStatus.NotRequested
            });
        }

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return booking;
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await _db.Bookings
            .Include(b => b.Items)
            .ThenInclude(i => i.Supplier)
            .Include(b => b.Client)
            .FirstOrDefaultAsync(b => b.Id == id);
    }
}
