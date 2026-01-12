using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Email.Services;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Services;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Bookings.Services;

public interface IBookingService
{
    Task<BookingConversionResult> ConvertFromQuoteAsync(int quoteId);
    Task<Booking?> GetByIdAsync(int id);
    Task<IReadOnlyList<BookingListItemDto>> GetRecentAsync(int take = 50);
    Task<BookingItemStatusUpdateResult> UpdateItemSupplierStatusAsync(int bookingId, int itemId, SupplierStatus newStatus);

    Task<BookingItemActionResult> SendBookingRequestAsync(int bookingId, int itemId, bool isReminder);
    Task<BookingItemActionResult> GenerateVoucherAsync(int bookingId, int itemId);
    Task<BookingItemActionResult> SendVoucherAsync(int bookingId, int itemId);
    Task<(byte[] PdfBytes, string FileName)?> GetVoucherPdfAsync(int itemId);
}

public class BookingService : IBookingService
{
    private readonly AppDbContext _db;
    private readonly IBookingNumberingService _numbering;
    private readonly IPricingService _pricing;
    private readonly IEmailService _email;
    private readonly IBookingVoucherPdfService _voucherPdf;

    public BookingService(
        AppDbContext db,
        IBookingNumberingService numbering,
        IPricingService pricing,
        IEmailService email,
        IBookingVoucherPdfService voucherPdf)
    {
        _db = db;
        _numbering = numbering;
        _pricing = pricing;
        _email = email;
        _voucherPdf = voucherPdf;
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
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.Seasons)
                        .ThenInclude(s => s.Rates)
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

        // Create one booking item per selected rate card.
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

            var (costTotal, sellTotal) = EstimateTotalsFromRateCard(quote, rc, start, end, nights);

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
                CostPrice = costTotal,
                SellingPrice = sellTotal,
                SupplierStatus = SupplierStatus.NotRequested
            });
        }

        booking.TotalCost = booking.Items.Sum(i => i.CostPrice * i.Quantity);
        booking.TotalSelling = booking.Items.Sum(i => i.SellingPrice * i.Quantity);
        booking.TotalProfit = booking.TotalSelling - booking.TotalCost;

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

    public async Task<BookingItemActionResult> SendBookingRequestAsync(int bookingId, int itemId, bool isReminder)
    {
        var booking = await _db.Bookings
            .Include(b => b.Items)
                .ThenInclude(i => i.Supplier)
            .Include(b => b.Client)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null) return BookingItemActionResult.Fail("Booking not found");

        var item = booking.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return BookingItemActionResult.Fail("Booking item not found");

        if (!_email.IsConfigured)
        {
            return BookingItemActionResult.Fail("Email is not configured");
        }

        if (item.Supplier == null || string.IsNullOrWhiteSpace(item.Supplier.ContactEmail))
        {
            return BookingItemActionResult.Fail("Supplier email is missing");
        }

        // Status transitions
        if (!isReminder)
        {
            item.SupplierStatus = SupplierStatus.Requested;
            item.RequestedAt ??= DateTime.UtcNow;
        }
        else
        {
            if (item.SupplierStatus != SupplierStatus.Requested && item.SupplierStatus != SupplierStatus.Waitlisted)
            {
                return BookingItemActionResult.Fail("Reminders can only be sent for requested items");
            }
        }

        var agency = await _db.AgencySettings.AsNoTracking().FirstOrDefaultAsync() ?? new AgencySettings();

        var dateRange = item.EndDate.HasValue
            ? $"{item.ServiceDate:dd MMM}–{item.EndDate:dd MMM yyyy}"
            : $"{item.ServiceDate:dd MMM yyyy}";

        var subjectPrefix = isReminder ? "Reminder: " : "";
        var subject = $"{subjectPrefix}Booking Request - {dateRange} - {agency.AgencyName}";

        var leadGuest = string.IsNullOrWhiteSpace(booking.LeadGuestName) ? "(not set)" : booking.LeadGuestName;
        var nationality = string.IsNullOrWhiteSpace(booking.LeadGuestNationality) ? null : booking.LeadGuestNationality;

        var htmlBody = $@"
<p>Dear {System.Net.WebUtility.HtmlEncode(item.Supplier.ContactName ?? item.Supplier.Name)},</p>

<p>Please confirm availability for the following booking:</p>

<p>
  <strong>Our Reference:</strong> {System.Net.WebUtility.HtmlEncode(booking.BookingRef)}<br/>
  <strong>Service:</strong> {System.Net.WebUtility.HtmlEncode(item.ServiceName)}<br/>
  <strong>Dates:</strong> {System.Net.WebUtility.HtmlEncode(dateRange)}{(item.Nights.HasValue ? $" ({item.Nights.Value} night{(item.Nights.Value == 1 ? "" : "s")})" : "")}<br/>
  <strong>Guests:</strong> {booking.Pax} pax<br/>
  <strong>Lead Guest:</strong> {System.Net.WebUtility.HtmlEncode(leadGuest)}{(nationality != null ? $" ({System.Net.WebUtility.HtmlEncode(nationality)})" : "")}
</p>
{(string.IsNullOrWhiteSpace(booking.SpecialRequests) ? "" : $"<p><strong>Special Requests:</strong><br/>{System.Net.WebUtility.HtmlEncode(booking.SpecialRequests).Replace("\n", "<br/>")}</p>")}

<p>Please confirm with your reference number.</p>

<p>Thank you,<br/>
{System.Net.WebUtility.HtmlEncode(agency.AgencyName)} Team<br/>
{System.Net.WebUtility.HtmlEncode(agency.Phone ?? "")}
</p>
";

        var result = await _email.SendEmailAsync(item.Supplier.ContactEmail, subject, htmlBody);
        if (!result.Success)
        {
            return BookingItemActionResult.Fail(result.ErrorMessage ?? "Failed to send email");
        }

        await _db.SaveChangesAsync();
        return BookingItemActionResult.Ok();
    }

    public async Task<BookingItemActionResult> GenerateVoucherAsync(int bookingId, int itemId)
    {
        var booking = await _db.Bookings
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
        if (booking == null) return BookingItemActionResult.Fail("Booking not found");

        var item = booking.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return BookingItemActionResult.Fail("Booking item not found");

        if (item.SupplierStatus != SupplierStatus.Confirmed)
        {
            return BookingItemActionResult.Fail("Voucher can only be generated after supplier confirmation");
        }

        if (item.VoucherGenerated)
        {
            return BookingItemActionResult.Ok();
        }

        var itemSeq = booking.Items.OrderBy(i => i.Id).Select((x, idx) => new { x.Id, Seq = idx + 1 })
            .FirstOrDefault(x => x.Id == itemId)?.Seq ?? 1;

        var year = DateTime.UtcNow.Year;
        var bookingNumeric = ExtractBookingSequence(booking.BookingRef) ?? booking.Id.ToString("D4");
        item.VoucherNumber = $"V-{year}-{bookingNumeric}-{itemSeq:00}";
        item.VoucherGenerated = true;
        item.VoucherGeneratedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return BookingItemActionResult.Ok();
    }

    public async Task<BookingItemActionResult> SendVoucherAsync(int bookingId, int itemId)
    {
        var booking = await _db.Bookings
            .Include(b => b.Items)
                .ThenInclude(i => i.Supplier)
            .Include(b => b.Client)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
        if (booking == null) return BookingItemActionResult.Fail("Booking not found");

        var item = booking.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return BookingItemActionResult.Fail("Booking item not found");

        if (!_email.IsConfigured)
        {
            return BookingItemActionResult.Fail("Email is not configured");
        }

        if (item.Supplier == null || string.IsNullOrWhiteSpace(item.Supplier.ContactEmail))
        {
            return BookingItemActionResult.Fail("Supplier email is missing");
        }

        if (item.SupplierStatus != SupplierStatus.Confirmed)
        {
            return BookingItemActionResult.Fail("Voucher can only be sent after supplier confirmation");
        }

        if (!item.VoucherGenerated || string.IsNullOrWhiteSpace(item.VoucherNumber))
        {
            return BookingItemActionResult.Fail("Generate voucher before sending");
        }

        if (item.VoucherSent)
        {
            return BookingItemActionResult.Ok();
        }

        var pdf = await GetVoucherPdfAsync(itemId);
        if (pdf == null)
        {
            return BookingItemActionResult.Fail("Unable to generate voucher PDF");
        }

        var agency = await _db.AgencySettings.AsNoTracking().FirstOrDefaultAsync() ?? new AgencySettings();
        var subject = $"Service Voucher - {booking.BookingRef} - {item.ServiceName}";

        var htmlBody = $@"
<p>Dear {System.Net.WebUtility.HtmlEncode(item.Supplier.ContactName ?? item.Supplier.Name)},</p>

<p>Please find attached the service voucher for:</p>

<p>
  <strong>Our Reference:</strong> {System.Net.WebUtility.HtmlEncode(booking.BookingRef)}<br/>
  <strong>Voucher No:</strong> {System.Net.WebUtility.HtmlEncode(item.VoucherNumber)}<br/>
  <strong>Service:</strong> {System.Net.WebUtility.HtmlEncode(item.ServiceName)}
</p>

<p>Thank you,<br/>
{System.Net.WebUtility.HtmlEncode(agency.AgencyName)} Team</p>
";

        var result = await _email.SendEmailAsync(
            item.Supplier.ContactEmail,
            subject,
            htmlBody,
            attachments: new List<EmailAttachment>
            {
                new EmailAttachment { FileName = pdf.Value.FileName, Content = pdf.Value.PdfBytes, ContentType = "application/pdf" }
            });

        if (!result.Success)
        {
            return BookingItemActionResult.Fail(result.ErrorMessage ?? "Failed to send voucher");
        }

        item.VoucherSent = true;
        item.VoucherSentAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return BookingItemActionResult.Ok();
    }

    public async Task<(byte[] PdfBytes, string FileName)?> GetVoucherPdfAsync(int itemId)
    {
        var item = await _db.BookingItems
            .Include(i => i.Booking)
                .ThenInclude(b => b!.Client)
            .Include(i => i.Supplier)
            .FirstOrDefaultAsync(i => i.Id == itemId);

        if (item?.Booking == null) return null;
        if (!item.VoucherGenerated || string.IsNullOrWhiteSpace(item.VoucherNumber)) return null;

        var agency = await _db.AgencySettings.AsNoTracking().FirstOrDefaultAsync() ?? new AgencySettings();
        var pdfBytes = _voucherPdf.Generate(item.Booking, item, agency);
        var safeVoucher = item.VoucherNumber.Replace("/", "-");
        return (pdfBytes, $"{safeVoucher}.pdf");
    }

    private (decimal CostTotal, decimal SellingTotal) EstimateTotalsFromRateCard(
        Quote quote,
        Modules.RateCards.Entities.RateCard? rateCard,
        DateOnly? travelStart,
        DateOnly? travelEnd,
        int? nights)
    {
        if (rateCard == null) return (0m, 0m);

        var season = FindBestSeason(rateCard, travelStart) ?? rateCard.Seasons.OrderBy(s => s.SortOrder).FirstOrDefault();
        var rate = season?.Rates?.Where(r => r.IsIncluded).OrderBy(r => r.RoomTypeId).ThenBy(r => r.RateCategoryId ?? 0).FirstOrDefault();
        if (rate == null) return (0m, 0m);

        var baseCost = rate.WeekdayRate;

        // If this looks like an accommodation item and we have nights, estimate total cost for the stay.
        var isHotel = rateCard.InventoryItem?.Type == Modules.Inventory.Entities.InventoryType.Hotel;
        var multiplier = (isHotel && nights.HasValue && nights.Value > 0) ? nights.Value : 1;

        var conversionRate = _pricing.GetConversionRate(rateCard.ContractCurrency, quote.OutputCurrency);
        var costConverted = baseCost * conversionRate;
        var costTotal = costConverted * multiplier;

        var sellingUnit = _pricing.ConvertAndMarkup(baseCost, rateCard.ContractCurrency, quote.OutputCurrency, quote.MarkupPercentage);
        var sellingTotal = sellingUnit * multiplier;

        return (costTotal, sellingTotal);
    }

    private static Modules.RateCards.Entities.RateSeason? FindBestSeason(Modules.RateCards.Entities.RateCard rateCard, DateOnly? travelStart)
    {
        if (!travelStart.HasValue) return null;

        return rateCard.Seasons
            .Where(s => !s.IsBlackout)
            .OrderBy(s => s.SortOrder)
            .FirstOrDefault(s => travelStart.Value >= s.StartDate && travelStart.Value <= s.EndDate);
    }

    private static string? ExtractBookingSequence(string bookingRef)
    {
        // Expected: BK-YYYY-####
        var parts = bookingRef.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length >= 3) return parts[^1];
        return null;
    }
}
