using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Bookings.Services;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Tests;

public class BookingServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly BookingService _sut;

    public BookingServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _sut = new BookingService(_db, new BookingNumberingService(_db));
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
}
