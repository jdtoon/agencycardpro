using AgencyCardPro.Data;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.Quotes.Services;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace AgencyCardPro.Tests;

/// <summary>
/// Unit tests for QuoteService.
/// </summary>
public class QuoteServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly QuoteService _sut;
    private readonly Mock<IQuoteViewModelBuilder> _viewModelBuilderMock;
    private readonly Mock<ILogger<QuoteService>> _loggerMock;

    public QuoteServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _viewModelBuilderMock = new Mock<IQuoteViewModelBuilder>();
        _loggerMock = new Mock<ILogger<QuoteService>>();
        _sut = new QuoteService(_db, _viewModelBuilderMock.Object, _loggerMock.Object);

        SeedTestData();
    }

    private void SeedTestData()
    {
        // Seed currencies
        _db.Currencies.AddRange(
            new Currency { Code = "USD", Name = "US Dollar", Symbol = "$", IsActive = true },
            new Currency { Code = "ZAR", Name = "South African Rand", Symbol = "R", IsActive = true },
            new Currency { Code = "EUR", Name = "Euro", Symbol = "€", IsActive = true }
        );

        // Seed a destination
        var destination = new Destination { Id = 1, Name = "Cape Town", CountryCode = "ZA", IsActive = true };
        _db.Destinations.Add(destination);

        // Seed inventory items
        var hotel = new InventoryItem
        {
            Id = 1,
            Name = "Test Hotel",
            Type = InventoryType.Hotel,
            DestinationId = 1,
            Rating = 4
        };
        _db.InventoryItems.Add(hotel);

        // Seed rate cards
        var rateCard = new RateCard
        {
            Id = 1,
            Name = "Test Rate Card 2025",
            InventoryItemId = 1,
            ContractCurrency = "ZAR",
            Status = RateCardStatus.Active
        };
        _db.RateCards.Add(rateCard);

        // Seed quotes
        _db.Quotes.AddRange(
            new Quote
            {
                Id = 1,
                ReferenceNumber = "QT-2025-0001",
                ClientName = "Test Client",
                OutputCurrency = "USD",
                MarkupPercentage = 10,
                Status = QuoteStatus.Draft
            },
            new Quote
            {
                Id = 2,
                ReferenceNumber = "QT-2025-0002",
                ClientName = "Another Client",
                OutputCurrency = "EUR",
                MarkupPercentage = 15,
                Status = QuoteStatus.Sent
            }
        );

        _db.SaveChanges();
    }

    public void Dispose()
    {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    // === GetAllQuotesAsync Tests ===

    [Fact]
    public async Task GetAllQuotesAsync_ReturnsAllQuotes()
    {
        var result = await _sut.GetAllQuotesAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllQuotesAsync_OrderedByCreatedAtDescending()
    {
        var result = await _sut.GetAllQuotesAsync();

        Assert.True(result[0].CreatedAt >= result[1].CreatedAt);
    }

    // === GetQuoteByIdAsync Tests ===

    [Fact]
    public async Task GetQuoteByIdAsync_ExistingId_ReturnsQuote()
    {
        var result = await _sut.GetQuoteByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("QT-2025-0001", result.ReferenceNumber);
    }

    [Fact]
    public async Task GetQuoteByIdAsync_NonExistingId_ReturnsNull()
    {
        var result = await _sut.GetQuoteByIdAsync(999);

        Assert.Null(result);
    }

    // === GetPaginatedQuotesAsync Tests ===

    [Fact]
    public async Task GetPaginatedQuotesAsync_NoFilter_ReturnsAllQuotes()
    {
        var filter = new QuoteFilterDto();

        var result = await _sut.GetPaginatedQuotesAsync(filter, page: 1);

        Assert.Equal(2, result.TotalCount);
    }

    [Fact]
    public async Task GetPaginatedQuotesAsync_FilterByStatus_ReturnsFilteredQuotes()
    {
        var filter = new QuoteFilterDto { Status = "Draft" };

        var result = await _sut.GetPaginatedQuotesAsync(filter, page: 1);

        Assert.Equal(1, result.TotalCount);
        Assert.All(result.Items, q => Assert.Equal(QuoteStatus.Draft, q.Status));
    }

    [Fact]
    public async Task GetPaginatedQuotesAsync_SearchByClientName_ReturnsMatchingQuotes()
    {
        var filter = new QuoteFilterDto { Search = "Another" };

        var result = await _sut.GetPaginatedQuotesAsync(filter, page: 1);

        Assert.Single(result.Items);
        Assert.Contains("Another", result.Items[0].ClientName);
    }

    [Fact]
    public async Task GetPaginatedQuotesAsync_SearchByReferenceNumber_ReturnsMatchingQuotes()
    {
        var filter = new QuoteFilterDto { Search = "0001" };

        var result = await _sut.GetPaginatedQuotesAsync(filter, page: 1);

        Assert.Single(result.Items);
        Assert.Equal("QT-2025-0001", result.Items[0].ReferenceNumber);
    }

    // === GetActiveCurrenciesAsync Tests ===

    [Fact]
    public async Task GetActiveCurrenciesAsync_ReturnsOnlyActiveCurrencies()
    {
        // Add an inactive currency
        _db.Currencies.Add(new Currency { Code = "GBP", Name = "British Pound", Symbol = "£", IsActive = false });
        await _db.SaveChangesAsync();

        var result = await _sut.GetActiveCurrenciesAsync();

        Assert.Equal(3, result.Count);
        Assert.All(result, c => Assert.True(c.IsActive));
    }

    // === GetDistinctDestinationsAsync Tests ===

    [Fact]
    public async Task GetDistinctDestinationsAsync_ReturnsDistinctDestinations()
    {
        var result = await _sut.GetDistinctDestinationsAsync();

        Assert.Single(result);
        Assert.Contains("Cape Town", result);
    }

    // === UpdateStatusAsync Tests ===

    [Fact]
    public async Task UpdateStatusAsync_ValidQuote_UpdatesStatus()
    {
        var result = await _sut.UpdateStatusAsync(1, QuoteStatus.Sent);

        Assert.Equal(QuoteStatus.Sent, result.Status);
        
        // Verify persisted
        var quote = await _db.Quotes.FindAsync(1);
        Assert.Equal(QuoteStatus.Sent, quote!.Status);
    }

    // === DeleteQuoteAsync Tests ===

    [Fact]
    public async Task DeleteQuoteAsync_ValidQuote_DeletesQuote()
    {
        await _sut.DeleteQuoteAsync(1);

        var quote = await _db.Quotes.FindAsync(1);
        Assert.Null(quote);
    }

    [Fact]
    public async Task DeleteQuoteAsync_NonExistingQuote_ThrowsException()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.DeleteQuoteAsync(999)
        );
    }

    // === GetRateCardsForSelectorAsync Tests ===

    [Fact]
    public async Task GetRateCardsForSelectorAsync_NoFilters_ReturnsActiveRateCards()
    {
        var result = await _sut.GetRateCardsForSelectorAsync();

        Assert.Single(result);
        Assert.Equal("Test Rate Card 2025", result[0].Name);
    }

    [Fact]
    public async Task GetRateCardsForSelectorAsync_FilterByType_ReturnsMatchingRateCards()
    {
        var result = await _sut.GetRateCardsForSelectorAsync(type: "Hotel");

        Assert.Single(result);
    }

    [Fact]
    public async Task GetRateCardsForSelectorAsync_FilterByDestination_ReturnsMatchingRateCards()
    {
        var result = await _sut.GetRateCardsForSelectorAsync(destination: "Cape Town");

        Assert.Single(result);
    }

    [Fact]
    public async Task GetRateCardsForSelectorAsync_SearchByName_ReturnsMatchingRateCards()
    {
        var result = await _sut.GetRateCardsForSelectorAsync(search: "2025");

        Assert.Single(result);
    }

    [Fact]
    public async Task GetRateCardsForSelectorAsync_NoMatch_ReturnsEmptyList()
    {
        var result = await _sut.GetRateCardsForSelectorAsync(search: "NonExistent");

        Assert.Empty(result);
    }
}
