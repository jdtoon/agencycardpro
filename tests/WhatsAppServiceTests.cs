using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using AgencyCardPro.Modules.WhatsApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AgencyCardPro.Tests;

public class WhatsAppServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly WhatsAppService _sut;
    private readonly WhatsAppSettings _settings;

    public WhatsAppServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        
        _settings = new WhatsAppSettings
        {
            DefaultCountryCode = null,
            UseWebLinks = false
        };
        
        var settingsOptions = Options.Create(_settings);
        var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<WhatsAppService>();
        
        _sut = new WhatsAppService(settingsOptions, _db, logger);
    }

    public void Dispose()
    {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    [Fact]
    public async Task GenerateBookingConfirmationLink_ReturnsSuccess_WithValidBooking()
    {
        // Arrange
        var client = new Client
        {
            Name = "Test Client",
            Phone = "+1234567890",
            ClientType = ClientType.Individual,
            Status = ClientStatus.Active
        };
        _db.Set<Client>().Add(client);
        await _db.SaveChangesAsync();

        var booking = new Booking
        {
            BookingRef = "BK-2026-0001",
            ClientId = client.Id,
            Status = BookingStatus.Confirmed,
            TravelStartDate = new DateOnly(2026, 3, 15),
            Pax = 2,
            LeadGuestName = "John Doe",
            TotalCost = 1000,
            TotalSelling = 1200,
            TotalProfit = 200,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD"
        };
        _db.Set<Booking>().Add(booking);
        await _db.SaveChangesAsync();

        var request = new WhatsAppBookingConfirmationRequest
        {
            BookingId = booking.Id
        };

        // Act
        var result = await _sut.GenerateBookingConfirmationLinkAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.DeepLink);
        Assert.NotNull(result.PhoneNumber);
        Assert.Contains("wa.me", result.DeepLink);
        Assert.Contains("1234567890", result.DeepLink);
        Assert.Contains("BK-2026-0001", result.MessagePreview);
    }

    [Fact]
    public async Task GenerateBookingConfirmationLink_UsesContactPhone_WhenContactIdProvided()
    {
        // Arrange
        var client = new Client
        {
            Name = "Test Company",
            Phone = "+1111111111",
            ClientType = ClientType.Company,
            Status = ClientStatus.Active
        };
        _db.Set<Client>().Add(client);
        await _db.SaveChangesAsync();

        var contact = new ClientContact
        {
            ClientId = client.Id,
            Name = "Contact Person",
            Phone = "+2222222222",
            IsPrimary = false
        };
        _db.Set<ClientContact>().Add(contact);
        await _db.SaveChangesAsync();

        var booking = new Booking
        {
            BookingRef = "BK-2026-0002",
            ClientId = client.Id,
            Status = BookingStatus.Provisional,
            Pax = 1,
            TotalCost = 500,
            TotalSelling = 600,
            TotalProfit = 100,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD"
        };
        _db.Set<Booking>().Add(booking);
        await _db.SaveChangesAsync();

        var request = new WhatsAppBookingConfirmationRequest
        {
            BookingId = booking.Id,
            ContactId = contact.Id
        };

        // Act
        var result = await _sut.GenerateBookingConfirmationLinkAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.Contains("2222222222", result.DeepLink);
    }

    [Fact]
    public async Task GenerateBookingConfirmationLink_ReturnsFailed_WhenNoPhoneNumber()
    {
        // Arrange
        var client = new Client
        {
            Name = "No Phone Client",
            Phone = null,
            ClientType = ClientType.Individual,
            Status = ClientStatus.Active
        };
        _db.Set<Client>().Add(client);
        await _db.SaveChangesAsync();

        var booking = new Booking
        {
            BookingRef = "BK-2026-0003",
            ClientId = client.Id,
            Status = BookingStatus.Provisional,
            Pax = 1,
            TotalCost = 100,
            TotalSelling = 150,
            TotalProfit = 50,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD"
        };
        _db.Set<Booking>().Add(booking);
        await _db.SaveChangesAsync();

        var request = new WhatsAppBookingConfirmationRequest
        {
            BookingId = booking.Id
        };

        // Act
        var result = await _sut.GenerateBookingConfirmationLinkAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("No phone number", result.ErrorMessage);
    }

    [Fact]
    public async Task GenerateSupplierReminderLink_ReturnsSuccess_WithValidBookingItem()
    {
        // Arrange
        var client = new Client
        {
            Name = "Test Client",
            ClientType = ClientType.Individual,
            Status = ClientStatus.Active
        };
        _db.Set<Client>().Add(client);
        await _db.SaveChangesAsync();

        var supplier = new Supplier
        {
            Name = "Test Hotel",
            ContactPhone = "+9876543210"
        };
        _db.Set<Supplier>().Add(supplier);
        await _db.SaveChangesAsync();

        var booking = new Booking
        {
            BookingRef = "BK-2026-0004",
            ClientId = client.Id,
            Status = BookingStatus.Confirmed,
            Pax = 2,
            TotalCost = 1000,
            TotalSelling = 1200,
            TotalProfit = 200,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD"
        };
        _db.Set<Booking>().Add(booking);
        await _db.SaveChangesAsync();

        var bookingItem = new BookingItem
        {
            BookingId = booking.Id,
            SupplierId = supplier.Id,
            ServiceName = "Hotel Stay",
            ServiceType = "Accommodation",
            ServiceDate = new DateOnly(2026, 3, 15),
            Nights = 3,
            Pax = 2,
            CostPrice = 300,
            SellingPrice = 400,
            CostCurrencyCode = "USD",
            SupplierStatus = SupplierStatus.Requested
        };
        _db.Set<BookingItem>().Add(bookingItem);
        await _db.SaveChangesAsync();

        var request = new WhatsAppSupplierReminderRequest
        {
            BookingItemId = bookingItem.Id
        };

        // Act
        var result = await _sut.GenerateSupplierReminderLinkAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.DeepLink);
        Assert.Contains("9876543210", result.DeepLink);
        Assert.Contains("Hotel Stay", result.MessagePreview);
        Assert.Contains("BK-2026-0004", result.MessagePreview);
    }

    [Fact]
    public async Task GenerateSupplierReminderLink_ReturnsFailed_WhenNoSupplierPhone()
    {
        // Arrange
        var client = new Client
        {
            Name = "Test Client",
            ClientType = ClientType.Individual,
            Status = ClientStatus.Active
        };
        _db.Set<Client>().Add(client);
        await _db.SaveChangesAsync();

        var supplier = new Supplier
        {
            Name = "No Phone Supplier",
            ContactPhone = null
        };
        _db.Set<Supplier>().Add(supplier);
        await _db.SaveChangesAsync();

        var booking = new Booking
        {
            BookingRef = "BK-2026-0005",
            ClientId = client.Id,
            Status = BookingStatus.Provisional,
            Pax = 1,
            TotalCost = 100,
            TotalSelling = 150,
            TotalProfit = 50,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD"
        };
        _db.Set<Booking>().Add(booking);
        await _db.SaveChangesAsync();

        var bookingItem = new BookingItem
        {
            BookingId = booking.Id,
            SupplierId = supplier.Id,
            ServiceName = "Transfer",
            ServiceType = "Transport",
            CostPrice = 50,
            SellingPrice = 75,
            CostCurrencyCode = "USD",
            SupplierStatus = SupplierStatus.NotRequested
        };
        _db.Set<BookingItem>().Add(bookingItem);
        await _db.SaveChangesAsync();

        var request = new WhatsAppSupplierReminderRequest
        {
            BookingItemId = bookingItem.Id
        };

        // Act
        var result = await _sut.GenerateSupplierReminderLinkAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no phone number", result.ErrorMessage);
    }

    [Fact]
    public async Task GeneratePaymentReminderLink_ReturnsSuccess_WithValidBooking()
    {
        // Arrange
        var client = new Client
        {
            Name = "Test Client",
            Phone = "+5555555555",
            ClientType = ClientType.Individual,
            Status = ClientStatus.Active
        };
        _db.Set<Client>().Add(client);
        await _db.SaveChangesAsync();

        var booking = new Booking
        {
            BookingRef = "BK-2026-0006",
            ClientId = client.Id,
            Status = BookingStatus.Confirmed,
            TravelStartDate = new DateOnly(2026, 4, 10),
            Pax = 4,
            TotalCost = 2000,
            TotalSelling = 2500,
            TotalProfit = 500,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD"
        };
        _db.Set<Booking>().Add(booking);
        await _db.SaveChangesAsync();

        var request = new WhatsAppPaymentReminderRequest
        {
            BookingId = booking.Id,
            AmountDue = 1250.00m
        };

        // Act
        var result = await _sut.GeneratePaymentReminderLinkAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.DeepLink);
        Assert.Contains("5555555555", result.DeepLink);
        Assert.Contains("Payment Reminder", result.MessagePreview);
        // Amount should be formatted (culture-specific - could be "1,250.00" or "1 250,00" or "1250.00")
        Assert.Contains("USD", result.MessagePreview);
        Assert.Contains("BK-2026-0006", result.MessagePreview);
    }

    [Fact]
    public void GenerateDeepLink_UrlEncodesMessage_Correctly()
    {
        // Arrange
        var client = new Client
        {
            Name = "Test Client",
            Phone = "+1234567890",
            ClientType = ClientType.Individual,
            Status = ClientStatus.Active
        };
        _db.Set<Client>().Add(client);
        _db.SaveChanges();

        var booking = new Booking
        {
            BookingRef = "BK-2026-0007",
            ClientId = client.Id,
            Status = BookingStatus.Confirmed,
            LeadGuestName = "Test & Special <Characters>",
            Pax = 1,
            TotalCost = 100,
            TotalSelling = 150,
            TotalProfit = 50,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD"
        };
        _db.Set<Booking>().Add(booking);
        _db.SaveChanges();

        var request = new WhatsAppBookingConfirmationRequest
        {
            BookingId = booking.Id
        };

        // Act
        var result = _sut.GenerateBookingConfirmationLinkAsync(request).Result;

        // Assert
        Assert.True(result.Success);
        Assert.DoesNotContain("&", result.DeepLink);
        Assert.DoesNotContain("<", result.DeepLink);
        Assert.DoesNotContain(">", result.DeepLink);
        Assert.Contains("%", result.DeepLink); // URL encoding present
    }

    [Fact]
    public async Task GenerateDeepLink_UsesWebLinks_WhenConfigured()
    {
        // Arrange
        _settings.UseWebLinks = true;

        var client = new Client
        {
            Name = "Test Client",
            Phone = "+1234567890",
            ClientType = ClientType.Individual,
            Status = ClientStatus.Active
        };
        _db.Set<Client>().Add(client);
        await _db.SaveChangesAsync();

        var booking = new Booking
        {
            BookingRef = "BK-2026-0008",
            ClientId = client.Id,
            Status = BookingStatus.Provisional,
            Pax = 1,
            TotalCost = 100,
            TotalSelling = 150,
            TotalProfit = 50,
            CostCurrencyCode = "USD",
            SellingCurrencyCode = "USD"
        };
        _db.Set<Booking>().Add(booking);
        await _db.SaveChangesAsync();

        var request = new WhatsAppBookingConfirmationRequest
        {
            BookingId = booking.Id
        };

        // Act
        var result = await _sut.GenerateBookingConfirmationLinkAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.Contains("web.whatsapp.com", result.DeepLink);
        Assert.DoesNotContain("wa.me", result.DeepLink);
    }
}
