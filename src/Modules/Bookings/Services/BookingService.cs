using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Bookings.Services;

public interface IBookingService
{
    Task<BookingConversionResult> ConvertFromQuoteAsync(int quoteId);
    Task<Booking?> GetByIdAsync(int id);
    Task<IReadOnlyList<BookingListItemDto>> GetRecentAsync(int take = 50);
    Task<BookingItemStatusUpdateResult> UpdateItemSupplierStatusAsync(int bookingId, int itemId, SupplierStatus newStatus);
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

    public async Task<IReadOnlyList<BookingListItemDto>> GetRecentAsync(int take = 50)
    {
        return await _db.Bookings
            .AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .Take(Math.Max(1, take))
            .Select(b => new BookingListItemDto
            {
                Id = b.Id,
                BookingRef = b.BookingRef,
                ClientName = b.Client != null ? b.Client.Name : $"Client #{b.ClientId}",
                Status = b.Status.ToString(),
                QuoteId = b.QuoteId,
                TravelStartDate = b.TravelStartDate,
                TravelEndDate = b.TravelEndDate,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<BookingConversionResult> ConvertFromQuoteAsync(int quoteId)
    {
        var quote = await _db.Quotes
            .Include(q => q.QuoteRateCards)
            .ThenInclude(qrc => qrc.RateCard)
                .ThenInclude(rc => rc!.InventoryItem)
                    .ThenInclude(ii => ii!.SupplierEntity)
            .FirstOrDefaultAsync(q => q.Id == quoteId);

        if (quote == null)
        {
            return BookingConversionResult.Fail($"Quote {quoteId} not found");
        }

        if (!quote.ClientId.HasValue)
        {
            return BookingConversionResult.Fail("Quote must be linked to a client before converting to a booking");
        }

        // Prevent duplicate booking conversion for the same quote.
        var existing = await _db.Bookings
            .AsNoTracking()
            .Include(b => b.Client)
            .FirstOrDefaultAsync(b => b.QuoteId == quoteId);
        if (existing != null)
        {
            return BookingConversionResult.Ok(new BookingListItemDto
            {
                Id = existing.Id,
                BookingRef = existing.BookingRef,
                ClientName = existing.Client?.Name ?? quote.ClientName,
                Status = existing.Status.ToString(),
                QuoteId = existing.QuoteId,
                TravelStartDate = existing.TravelStartDate,
                TravelEndDate = existing.TravelEndDate,
                CreatedAt = existing.CreatedAt
            }, alreadyExisted: true);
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

        return BookingConversionResult.Ok(new BookingListItemDto
        {
            Id = booking.Id,
            BookingRef = booking.BookingRef,
            ClientName = quote.ClientName,
            Status = booking.Status.ToString(),
            QuoteId = booking.QuoteId,
            TravelStartDate = booking.TravelStartDate,
            TravelEndDate = booking.TravelEndDate,
            CreatedAt = booking.CreatedAt
        }, alreadyExisted: false);
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await _db.Bookings
            .Include(b => b.Items)
            .ThenInclude(i => i.Supplier)
            .Include(b => b.Client)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<BookingItemStatusUpdateResult> UpdateItemSupplierStatusAsync(int bookingId, int itemId, SupplierStatus newStatus)
    {
        var booking = await _db.Bookings
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
        {
            return BookingItemStatusUpdateResult.Fail("Booking not found");
        }

        var item = booking.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
        {
            return BookingItemStatusUpdateResult.Fail("Booking item not found");
        }

        item.SupplierStatus = newStatus;

        switch (newStatus)
        {
            case SupplierStatus.Requested:
                item.RequestedAt = DateTime.UtcNow;
                break;

            case SupplierStatus.Confirmed:
                item.ConfirmedAt = DateTime.UtcNow;
                break;
        }

        // Keep booking status coherent: confirmed only when all items are confirmed.
        if (booking.Items.Count > 0 && booking.Items.All(i => i.SupplierStatus == SupplierStatus.Confirmed))
        {
            booking.Status = BookingStatus.Confirmed;
            booking.ConfirmedAt ??= DateTime.UtcNow;
        }
        else
        {
            if (booking.Status == BookingStatus.Confirmed)
            {
                booking.Status = BookingStatus.Provisional;
                booking.ConfirmedAt = null;
            }
        }

        // Recalculate totals (placeholder until pricing mapping is implemented).
        booking.TotalCost = booking.Items.Sum(i => i.CostPrice * i.Quantity);
        booking.TotalSelling = booking.Items.Sum(i => i.SellingPrice * i.Quantity);
        booking.TotalProfit = booking.TotalSelling - booking.TotalCost;

        await _db.SaveChangesAsync();
        return BookingItemStatusUpdateResult.Ok(newStatus);
    }
}
