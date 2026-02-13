using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Bookings.Services;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Email.Services;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using AgencyCardPro.Modules.Settings.Services;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Tests;

public class BookingServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly BookingService _sut;

    private sealed class FakeEmailService : IEmailService
    {
        public bool IsConfigured => false;

        public Task<EmailResult> SendEmailAsync(string to, string subject, string htmlBody, List<EmailAttachment>? attachments = null)
            => Task.FromResult(EmailResult.Failed("Email is not configured"));

        public Task<EmailResult> SendQuoteEmailAsync(SendQuoteEmailRequest request)
            => Task.FromResult(EmailResult.Failed("Not used in tests"));

        public Task<List<QuoteEmailLogDto>> GetEmailHistoryAsync(int quoteId)
            => Task.FromResult(new List<QuoteEmailLogDto>());

        public Task<QuoteEmailModalDto?> GetEmailModalDataAsync(int quoteId)
            => Task.FromResult<QuoteEmailModalDto?>(null);
    }

    private sealed class CapturingEmailService : IEmailService
    {
        public bool IsConfigured => true;

        public string? LastTo { get; private set; }
        public string? LastSubject { get; private set; }
        public List<EmailAttachment>? LastAttachments { get; private set; }

        public Task<EmailResult> SendEmailAsync(string to, string subject, string htmlBody, List<EmailAttachment>? attachments = null)
        {
            LastTo = to;
            LastSubject = subject;
            LastAttachments = attachments;
            return Task.FromResult(EmailResult.Succeeded("test-message-id"));
        }

        public Task<EmailResult> SendQuoteEmailAsync(SendQuoteEmailRequest request)
            => Task.FromResult(EmailResult.Failed("Not used in tests"));

        public Task<List<QuoteEmailLogDto>> GetEmailHistoryAsync(int quoteId)
            => Task.FromResult(new List<QuoteEmailLogDto>());

        public Task<QuoteEmailModalDto?> GetEmailModalDataAsync(int quoteId)
            => Task.FromResult<QuoteEmailModalDto?>(null);
    }

    public BookingServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _sut = new BookingService(
            _db,
            new BookingNumberingService(_db),
            new PricingService(_db),
            new FakeEmailService(),
            new BookingVoucherPdfService());
    }

    public void Dispose()
    {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    [Fact]
    public async Task ConvertFromQuoteAsync_Fails_WhenQuoteMissingClientId()
    {
        _db.Quotes.Add(new Quote
        {
            Id = 10,
            ReferenceNumber = "QT-2025-0010",
            ClientName = "No Client Link",
            Status = QuoteStatus.Draft,
            OutputCurrency = "USD"
        });
        await _db.SaveChangesAsync();

        var result = await _sut.ConvertFromQuoteAsync(10);

        Assert.False(result.Success);
        Assert.Contains("linked to a client", result.ErrorMessage);
    }

    [Fact]
    public async Task ConvertFromQuoteAsync_CreatesBooking_AndIsIdempotent()
    {
        var client = new Client { Id = 1, Name = "Test Client" };
        _db.Clients.Add(client);

        _db.Quotes.Add(new Quote
        {
            Id = 11,
            ReferenceNumber = "QT-2025-0011",
            ClientId = 1,
            ClientName = "Test Client",
            Status = QuoteStatus.Accepted,
            OutputCurrency = "USD"
        });
        await _db.SaveChangesAsync();

        var first = await _sut.ConvertFromQuoteAsync(11);
        Assert.True(first.Success);
        Assert.NotNull(first.Booking);
        Assert.False(first.AlreadyExisted);

        var second = await _sut.ConvertFromQuoteAsync(11);
        Assert.True(second.Success);
        Assert.NotNull(second.Booking);
        Assert.True(second.AlreadyExisted);
        Assert.Equal(first.Booking!.Id, second.Booking!.Id);
    }

    [Fact]
    public async Task ConvertFromQuoteAsync_EstimatesTotals_FromRateCard_WhenRatesExist()
    {
        // Currency setup (same currency avoids conversion complexity)
        _db.Currencies.Add(new Currency { Code = "USD", Name = "US Dollar", Symbol = "$", ExchangeRate = 1m, IsActive = true, IsBaseCurrency = true });

        var supplier = new Supplier { Id = 10, Name = "Test Supplier", ContactEmail = "supplier@example.com" };
        var destination = new Destination { Id = 20, Name = "Test Destination" };
        var inventory = new InventoryItem
        {
            Id = 30,
            Name = "Test Lodge",
            Type = InventoryType.Hotel,
            DestinationId = destination.Id,
            SupplierId = supplier.Id
        };

        var rateCard = new RateCard
        {
            Id = 40,
            Name = "Test Rate Card",
            InventoryItemId = inventory.Id,
            ContractCurrency = "USD",
            Seasons = new List<RateSeason>
            {
                new RateSeason
                {
                    Id = 41,
                    Name = "Season",
                    StartDate = new DateOnly(2025, 1, 1),
                    EndDate = new DateOnly(2025, 12, 31),
                    SortOrder = 1,
                    Rates = new List<RoomRate>
                    {
                        new RoomRate
                        {
                            Id = 42,
                            RoomTypeId = 1,
                            WeekdayRate = 100m,
                            IsIncluded = true
                        }
                    }
                }
            }
        };

        _db.Suppliers.Add(supplier);
        _db.Destinations.Add(destination);
        _db.InventoryItems.Add(inventory);
        _db.RateCards.Add(rateCard);

        var client = new Client { Id = 1, Name = "Test Client" };
        _db.Clients.Add(client);

        _db.Quotes.Add(new Quote
        {
            Id = 12,
            ReferenceNumber = "QT-2025-0012",
            ClientId = 1,
            ClientName = "Test Client",
            Status = QuoteStatus.Accepted,
            OutputCurrency = "USD",
            MarkupPercentage = 10m,
            TravelStartDate = new DateOnly(2025, 3, 15),
            TravelEndDate = new DateOnly(2025, 3, 18),
            QuoteRateCards = new List<QuoteRateCard>
            {
                new QuoteRateCard { Id = 1, RateCardId = rateCard.Id, SortOrder = 0 }
            }
        });

        await _db.SaveChangesAsync();

        var result = await _sut.ConvertFromQuoteAsync(12);
        Assert.True(result.Success);

        var booking = await _db.Bookings.Include(b => b.Items).FirstAsync(b => b.QuoteId == 12);
        Assert.Single(booking.Items);
        Assert.True(booking.TotalCost > 0m);
        Assert.True(booking.TotalSelling > 0m);
        Assert.Equal(booking.TotalSelling - booking.TotalCost, booking.TotalProfit);
    }

    [Fact]
    public async Task UpdateItemSupplierStatusAsync_SetsBookingConfirmed_WhenAllItemsConfirmed()
    {
        var booking = new Booking
        {
            Id = 21,
            BookingRef = "BK-2025-0001",
            ClientId = 1,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD",
            Items = new List<BookingItem>
            {
                new BookingItem { Id = 100, ServiceName = "Hotel", ServiceType = "Hotel", SupplierStatus = SupplierStatus.Requested, SellingPrice = 10, CostPrice = 5 },
                new BookingItem { Id = 101, ServiceName = "Transfer", ServiceType = "Transfer", SupplierStatus = SupplierStatus.Requested, SellingPrice = 20, CostPrice = 10 }
            }
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        await _sut.UpdateItemSupplierStatusAsync(21, 100, SupplierStatus.Confirmed);
        var mid = await _db.Bookings.Include(b => b.Items).FirstAsync(b => b.Id == 21);
        Assert.Equal(BookingStatus.Provisional, mid.Status);

        await _sut.UpdateItemSupplierStatusAsync(21, 101, SupplierStatus.Confirmed);
        var updated = await _db.Bookings.Include(b => b.Items).FirstAsync(b => b.Id == 21);
        Assert.Equal(BookingStatus.Confirmed, updated.Status);
        Assert.NotNull(updated.ConfirmedAt);
        Assert.Equal(30m, updated.TotalSelling);
        Assert.Equal(15m, updated.TotalCost);
        Assert.Equal(15m, updated.TotalProfit);
    }

    [Fact]
    public async Task SendVoucherAsync_MarksItemVoucherSent_AndEmailsPdfAttachment()
    {
        var email = new CapturingEmailService();
        var localSut = new BookingService(
            _db,
            new BookingNumberingService(_db),
            new PricingService(_db),
            email,
            new BookingVoucherPdfService());

        var supplier = new Supplier { Id = 200, Name = "Supplier", ContactEmail = "supplier@example.com" };
        var client = new Client { Id = 201, Name = "Client" };

        var booking = new Booking
        {
            Id = 202,
            BookingRef = "BK-2025-0002",
            ClientId = client.Id,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD",
            Pax = 2,
            Items = new List<BookingItem>
            {
                new BookingItem
                {
                    Id = 203,
                    SupplierId = supplier.Id,
                    ServiceName = "Test Service",
                    ServiceType = "Transfer",
                    ServiceDate = new DateOnly(2025, 3, 15),
                    CostCurrencyCode = "USD",
                    CostPrice = 10m,
                    SellingPrice = 15m,
                    SupplierStatus = SupplierStatus.Confirmed,
                    VoucherGenerated = true,
                    VoucherGeneratedAt = DateTime.UtcNow,
                    VoucherNumber = "V-2025-0002-01"
                }
            }
        };

        _db.Suppliers.Add(supplier);
        _db.Clients.Add(client);
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        var result = await localSut.SendVoucherAsync(booking.Id, booking.Items[0].Id);
        Assert.True(result.Success);

        var updated = await _db.BookingItems.FirstAsync(i => i.Id == booking.Items[0].Id);
        Assert.True(updated.VoucherSent);
        Assert.NotNull(updated.VoucherSentAt);

        Assert.Equal("supplier@example.com", email.LastTo);
        Assert.NotNull(email.LastAttachments);
        Assert.Single(email.LastAttachments!);
        Assert.EndsWith(".pdf", email.LastAttachments![0].FileName);
        Assert.NotEmpty(email.LastAttachments![0].Content);
        Assert.Equal("application/pdf", email.LastAttachments![0].ContentType);
    }
}
