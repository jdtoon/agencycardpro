using AgencyCardPro.Data;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.RateCards.Services;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Tests;

/// <summary>
/// Unit tests for RateCardService.
/// </summary>
public class RateCardServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly RateCardService _sut;

    public RateCardServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _sut = new RateCardService(_db);

        SeedTestData();
    }

    private void SeedTestData()
    {
        // Seed currencies
        _db.Currencies.AddRange(
            new Currency { Code = "USD", Name = "US Dollar", Symbol = "$", IsActive = true },
            new Currency { Code = "ZAR", Name = "South African Rand", Symbol = "R", IsActive = true }
        );

        // Seed destinations
        var destination = new Destination { Id = 1, Name = "Cape Town", CountryCode = "ZA", IsActive = true };
        _db.Destinations.Add(destination);

        // Seed room types
        _db.RoomTypes.AddRange(
            new RoomType { Id = 1, Code = "STD", Name = "Standard", IsActive = true },
            new RoomType { Id = 2, Code = "DLX", Name = "Deluxe", IsActive = true }
        );

        // Seed meal plans
        _db.MealPlans.AddRange(
            new MealPlan { Id = 1, Code = "BB", Name = "Bed & Breakfast", IsActive = true },
            new MealPlan { Id = 2, Code = "HB", Name = "Half Board", IsActive = true }
        );

        // Seed inventory items
        var hotel1 = new InventoryItem { Id = 1, Name = "Hotel One", Type = InventoryType.Hotel, DestinationId = 1, Rating = 4 };
        var hotel2 = new InventoryItem { Id = 2, Name = "Hotel Two", Type = InventoryType.Hotel, DestinationId = 1, Rating = 5 };
        _db.InventoryItems.AddRange(hotel1, hotel2);

        // Seed rate cards
        _db.RateCards.AddRange(
            new RateCard
            {
                Id = 1,
                Name = "Hotel One 2025",
                InventoryItemId = 1,
                ContractCurrency = "ZAR",
                Status = RateCardStatus.Active,
                ValidFrom = new DateOnly(2025, 1, 1),
                ValidTo = new DateOnly(2025, 12, 31)
            },
            new RateCard
            {
                Id = 2,
                Name = "Hotel Two 2025",
                InventoryItemId = 2,
                ContractCurrency = "USD",
                Status = RateCardStatus.Draft
            },
            new RateCard
            {
                Id = 3,
                Name = "Hotel One Archived",
                InventoryItemId = 1,
                ContractCurrency = "ZAR",
                Status = RateCardStatus.Archived
            }
        );

        // Seed seasons for rate card 1
        _db.RateSeasons.AddRange(
            new RateSeason
            {
                Id = 1,
                RateCardId = 1,
                Name = "Peak Season",
                StartDate = new DateOnly(2025, 12, 1),
                EndDate = new DateOnly(2025, 12, 31),
                SortOrder = 1
            },
            new RateSeason
            {
                Id = 2,
                RateCardId = 1,
                Name = "Low Season",
                StartDate = new DateOnly(2025, 1, 1),
                EndDate = new DateOnly(2025, 3, 31),
                SortOrder = 2
            }
        );

        _db.SaveChanges();
    }

    public void Dispose()
    {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    // === GetPaginatedListAsync Tests ===

    [Fact]
    public async Task GetPaginatedListAsync_NoFilters_ReturnsAllRateCards()
    {
        var filter = new RateCardFilterDto { PageSize = 10, Page = 1 };

        var result = await _sut.GetPaginatedListAsync(filter);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetPaginatedListAsync_FilterByStatus_ReturnsMatchingCards()
    {
        var filter = new RateCardFilterDto { Status = RateCardStatus.Active, PageSize = 10, Page = 1 };

        var result = await _sut.GetPaginatedListAsync(filter);

        Assert.Single(result);
        Assert.All(result, rc => Assert.Equal(RateCardStatus.Active, rc.Status));
    }

    [Fact]
    public async Task GetPaginatedListAsync_FilterByType_ReturnsMatchingCards()
    {
        var filter = new RateCardFilterDto { Type = "Hotel", PageSize = 10, Page = 1 };

        var result = await _sut.GetPaginatedListAsync(filter);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetPaginatedListAsync_SearchByName_ReturnsMatchingCards()
    {
        var filter = new RateCardFilterDto { Search = "Hotel One", PageSize = 10, Page = 1 };

        var result = await _sut.GetPaginatedListAsync(filter);

        Assert.Equal(2, result.Count);
        Assert.All(result, rc => Assert.Contains("Hotel One", rc.Name));
    }

    [Fact]
    public async Task GetPaginatedListAsync_Pagination_ReturnsCorrectPage()
    {
        var filter = new RateCardFilterDto { PageSize = 2, Page = 1 };

        var result = await _sut.GetPaginatedListAsync(filter);

        Assert.Equal(2, result.Count);
    }

    // === GetByIdAsync Tests ===

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsRateCard()
    {
        var result = await _sut.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Hotel One 2025", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        var result = await _sut.GetByIdAsync(999);

        Assert.Null(result);
    }

    // === GetWithSeasonsAsync Tests ===

    [Fact]
    public async Task GetWithSeasonsAsync_LoadsSeasons()
    {
        var result = await _sut.GetWithSeasonsAsync(1);

        Assert.NotNull(result);
        Assert.Equal(2, result.Seasons.Count);
    }

    // === GetActiveRoomTypesAsync Tests ===

    [Fact]
    public async Task GetActiveRoomTypesAsync_ReturnsOnlyActiveRoomTypes()
    {
        // Add inactive room type
        _db.RoomTypes.Add(new RoomType { Id = 3, Code = "STE", Name = "Suite", IsActive = false });
        await _db.SaveChangesAsync();

        var result = await _sut.GetActiveRoomTypesAsync();

        Assert.Equal(2, result.Count);
        Assert.All(result, rt => Assert.True(rt.IsActive));
    }

    // === GetActiveMealPlansAsync Tests ===

    [Fact]
    public async Task GetActiveMealPlansAsync_ReturnsOnlyActiveMealPlans()
    {
        var result = await _sut.GetActiveMealPlansAsync();

        Assert.Equal(2, result.Count);
        Assert.All(result, mp => Assert.True(mp.IsActive));
    }

    // === CreateAsync Tests ===

    [Fact]
    public async Task CreateAsync_ValidRateCard_CreatesAndReturnsCard()
    {
        var newCard = new RateCard
        {
            Name = "New Rate Card",
            InventoryItemId = 1,
            ContractCurrency = "USD"
        };

        var result = await _sut.CreateAsync(newCard);

        Assert.True(result.Id > 0);
        Assert.Equal(RateCardStatus.Draft, result.Status);
        
        var persisted = await _db.RateCards.FindAsync(result.Id);
        Assert.NotNull(persisted);
    }

    // === UpdateDetailsAsync Tests ===

    [Fact]
    public async Task UpdateDetailsAsync_ValidId_UpdatesDetails()
    {
        await _sut.UpdateDetailsAsync(1, "Updated Name", "USD", null, null, null, "Test notes");

        var updated = await _db.RateCards.FindAsync(1);
        Assert.Equal("Updated Name", updated!.Name);
        Assert.Equal("USD", updated.ContractCurrency);
        Assert.Equal("Test notes", updated.Notes);
    }

    // === DuplicateAsync Tests ===

    [Fact]
    public async Task DuplicateAsync_ValidRateCard_CreatesCopy()
    {
        var original = await _sut.GetWithSeasonsAsync(1);
        var originalSeasonCount = original!.Seasons.Count;

        var duplicate = await _sut.DuplicateAsync(1);

        Assert.NotEqual(original.Id, duplicate.Id);
        Assert.Contains("(Copy)", duplicate.Name);
        Assert.Equal(RateCardStatus.Draft, duplicate.Status);
        Assert.Equal(originalSeasonCount, duplicate.Seasons.Count);
    }

    // === DeleteAsync Tests ===

    [Fact]
    public async Task DeleteAsync_ValidId_DeletesRateCard()
    {
        await _sut.DeleteAsync(2); // Draft card

        var deleted = await _db.RateCards.FindAsync(2);
        Assert.Null(deleted);
    }

    // === Status Change Tests ===

    [Fact]
    public async Task ArchiveAsync_ActiveCard_SetsArchived()
    {
        await _sut.ArchiveAsync(1);

        var card = await _db.RateCards.FindAsync(1);
        Assert.Equal(RateCardStatus.Archived, card!.Status);
    }

    [Fact]
    public async Task SetDraftAsync_ArchivedCard_SetsDraft()
    {
        await _sut.SetDraftAsync(3);

        var card = await _db.RateCards.FindAsync(3);
        Assert.Equal(RateCardStatus.Draft, card!.Status);
    }

    // === Season Operations Tests ===

    [Fact]
    public async Task CreateSeasonAsync_ValidSeason_CreatesSeason()
    {
        var newSeason = new RateSeason
        {
            RateCardId = 2,
            Name = "Test Season",
            StartDate = new DateOnly(2025, 6, 1),
            EndDate = new DateOnly(2025, 8, 31),
            SortOrder = 1
        };

        var result = await _sut.CreateSeasonAsync(newSeason);

        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task HasOverlappingSeasonsAsync_NoOverlap_ReturnsFalse()
    {
        var result = await _sut.HasOverlappingSeasonsAsync(1, 0, new DateOnly(2025, 4, 1), new DateOnly(2025, 5, 31));

        Assert.False(result);
    }

    [Fact]
    public async Task HasOverlappingSeasonsAsync_WithOverlap_ReturnsTrue()
    {
        var result = await _sut.HasOverlappingSeasonsAsync(1, 0, new DateOnly(2025, 12, 15), new DateOnly(2025, 12, 31));

        Assert.True(result);
    }

    [Fact]
    public async Task HasOverlappingSeasonsAsync_SameSeason_ReturnsFalse()
    {
        // Checking overlap for the same season should return false (excluding itself)
        var result = await _sut.HasOverlappingSeasonsAsync(1, 1, new DateOnly(2025, 12, 1), new DateOnly(2025, 12, 31));

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteSeasonAsync_ValidSeason_DeletesSeason()
    {
        await _sut.DeleteSeasonAsync(1);

        var deleted = await _db.RateSeasons.FindAsync(1);
        Assert.Null(deleted);
    }

    // === GetTotalCountAsync Tests ===

    [Fact]
    public async Task GetTotalCountAsync_NoFilters_ReturnsTotalCount()
    {
        var filter = new RateCardFilterDto();

        var count = await _sut.GetTotalCountAsync(filter);

        Assert.Equal(3, count);
    }

    [Fact]
    public async Task GetTotalCountAsync_WithFilter_ReturnsFilteredCount()
    {
        var filter = new RateCardFilterDto { Status = RateCardStatus.Active };

        var count = await _sut.GetTotalCountAsync(filter);

        Assert.Equal(1, count);
    }
}
