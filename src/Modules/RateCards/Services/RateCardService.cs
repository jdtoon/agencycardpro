using AgencyCardPro.Data;
using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.RateCards.Services;

public interface IRateCardService
{
    // Query operations
    Task<List<RateCard>> GetPaginatedListAsync(RateCardFilterDto filter);
    Task<int> GetTotalCountAsync(RateCardFilterDto filter);
    Task<RateCard?> GetByIdAsync(int id);
    Task<RateCard?> GetWithSeasonsAsync(int id);
    Task<RateCard?> GetFullDetailsAsync(int id);
    Task<RateSeason?> GetSeasonWithRateCardAsync(int seasonId);
    
    // Dropdown data
    Task<List<InventoryItem>> GetInventoryItemsAsync();
    Task<List<InventoryItem>> GetInventoryItemsByTypeAsync(InventoryType type);
    Task<List<RoomType>> GetActiveRoomTypesAsync();
    Task<List<MealPlan>> GetActiveMealPlansAsync();
    Task<List<Currency>> GetActiveCurrenciesAsync();
    Task<List<RateCategory>> GetRateCategoriesAsync(InventoryType type);
    
    // Create/Update
    Task<RateCard> CreateAsync(RateCard model);
    Task UpdateDetailsAsync(int id, string name, string contractCurrency, int? defaultMealPlanId, DateOnly? validFrom, DateOnly? validTo, string? notes);
    Task<RateCard> DuplicateAsync(int id);
    Task DeleteAsync(int id);
    
    // Status changes
    Task<ActivateResult> ActivateAsync(int id, bool forceOverlap = false);
    Task ArchiveAsync(int id);
    Task SetDraftAsync(int id);
    
    // Season operations
    Task<RateSeason> CreateSeasonAsync(RateSeason model);
    Task UpdateSeasonAsync(RateSeason model);
    Task DeleteSeasonAsync(int id);
    Task<bool> HasOverlappingSeasonsAsync(int rateCardId, int seasonId, DateOnly startDate, DateOnly endDate);
    
    // Rate operations
    Task UpdateRateFieldAsync(int seasonId, int roomTypeId, string field, decimal? value);
    Task UpdateSimpleRateAsync(int seasonId, int? rateCategoryId, decimal rate);
    Task ToggleRoomIncludedAsync(int rateCardId, int roomTypeId);
    Task ToggleRateIncludedAsync(int seasonId, int rateCategoryId);
}

public class RateCardService : IRateCardService
{
    private readonly AppDbContext _db;

    public RateCardService(AppDbContext db)
    {
        _db = db;
    }

    #region Query Operations

    public async Task<List<RateCard>> GetPaginatedListAsync(RateCardFilterDto filter)
    {
        var query = BuildFilteredQuery(filter);

        var orderedQuery = query
            .OrderByDescending(r => r.Status == RateCardStatus.Active)
            .ThenByDescending(r => r.UpdatedAt);

        return await orderedQuery
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
    }

    public async Task<int> GetTotalCountAsync(RateCardFilterDto filter)
    {
        return await BuildFilteredQuery(filter).CountAsync();
    }

    private IQueryable<RateCard> BuildFilteredQuery(RateCardFilterDto filter)
    {
        var query = _db.RateCards
            .Include(r => r.InventoryItem)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filter.Type) && Enum.TryParse<InventoryType>(filter.Type, out var inventoryType))
        {
            query = query.Where(r => r.InventoryItem != null && r.InventoryItem.Type == inventoryType);
        }

        if (filter.ItemId.HasValue)
        {
            query = query.Where(r => r.InventoryItemId == filter.ItemId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(r => r.Status == filter.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.ToLower();
            query = query.Where(r => 
                r.Name.ToLower().Contains(term) || 
                (r.Notes != null && r.Notes.ToLower().Contains(term)) ||
                (r.InventoryItem != null && r.InventoryItem.Name.ToLower().Contains(term)));
        }

        return query;
    }

    public async Task<RateCard?> GetByIdAsync(int id)
    {
        return await _db.RateCards.FindAsync(id);
    }

    public async Task<RateCard?> GetWithSeasonsAsync(int id)
    {
        return await _db.RateCards
            .Include(r => r.InventoryItem)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RoomType)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.MealPlan)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<RateCard?> GetFullDetailsAsync(int id)
    {
        return await _db.RateCards
            .Include(r => r.InventoryItem)
            .Include(r => r.Seasons.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RoomType)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RateCategory)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<RateSeason?> GetSeasonWithRateCardAsync(int seasonId)
    {
        return await _db.RateSeasons
            .Include(s => s.RateCard)
                .ThenInclude(r => r!.InventoryItem)
            .FirstOrDefaultAsync(s => s.Id == seasonId);
    }

    #endregion

    #region Dropdown Data

    public async Task<List<InventoryItem>> GetInventoryItemsAsync()
    {
        return await _db.InventoryItems
            .OrderBy(x => x.Type)
            .ThenBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<List<InventoryItem>> GetInventoryItemsByTypeAsync(InventoryType type)
    {
        return await _db.InventoryItems
            .Where(x => x.Type == type)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<List<RoomType>> GetActiveRoomTypesAsync()
    {
        return await _db.RoomTypes
            .Where(r => r.IsActive)
            .OrderBy(r => r.SortOrder)
            .ToListAsync();
    }

    public async Task<List<MealPlan>> GetActiveMealPlansAsync()
    {
        return await _db.MealPlans
            .Where(m => m.IsActive)
            .OrderBy(m => m.SortOrder)
            .ToListAsync();
    }

    public async Task<List<Currency>> GetActiveCurrenciesAsync()
    {
        return await _db.Currencies
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();
    }

    public async Task<List<RateCategory>> GetRateCategoriesAsync(InventoryType type)
    {
        return await _db.RateCategories
            .Where(c => c.ForType == type && c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();
    }

    #endregion

    #region Create/Update

    public async Task<RateCard> CreateAsync(RateCard model)
    {
        model.CreatedAt = DateTime.UtcNow;
        model.UpdatedAt = DateTime.UtcNow;
        model.Status = RateCardStatus.Draft;

        _db.RateCards.Add(model);
        await _db.SaveChangesAsync();
        return model;
    }

    public async Task UpdateDetailsAsync(int id, string name, string contractCurrency, int? defaultMealPlanId, DateOnly? validFrom, DateOnly? validTo, string? notes)
    {
        var rateCard = await _db.RateCards.FindAsync(id)
            ?? throw new InvalidOperationException($"Rate card {id} not found");

        rateCard.Name = name;
        rateCard.ContractCurrency = contractCurrency;
        rateCard.DefaultMealPlanId = defaultMealPlanId;
        rateCard.ValidFrom = validFrom;
        rateCard.ValidTo = validTo;
        rateCard.Notes = notes;
        rateCard.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task<RateCard> DuplicateAsync(int id)
    {
        var source = await _db.RateCards
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new InvalidOperationException($"Rate card {id} not found");

        var newCard = new RateCard
        {
            Name = $"{source.Name} (Copy)",
            InventoryItemId = source.InventoryItemId,
            DefaultMealPlanId = source.DefaultMealPlanId,
            ContractCurrency = source.ContractCurrency,
            ValidFrom = source.ValidFrom,
            ValidTo = source.ValidTo,
            Status = RateCardStatus.Draft,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.RateCards.Add(newCard);
        await _db.SaveChangesAsync();

        // Copy seasons and rates
        foreach (var sourceSeason in source.Seasons)
        {
            var newSeason = new RateSeason
            {
                RateCardId = newCard.Id,
                Name = sourceSeason.Name,
                StartDate = sourceSeason.StartDate,
                EndDate = sourceSeason.EndDate,
                SortOrder = sourceSeason.SortOrder
            };
            _db.RateSeasons.Add(newSeason);
            await _db.SaveChangesAsync();

            foreach (var sourceRate in sourceSeason.Rates)
            {
                _db.RoomRates.Add(new RoomRate
                {
                    RateSeasonId = newSeason.Id,
                    RoomTypeId = sourceRate.RoomTypeId,
                    RateCategoryId = sourceRate.RateCategoryId,
                    MealPlanId = sourceRate.MealPlanId,
                    WeekdayRate = sourceRate.WeekdayRate,
                    WeekendRate = sourceRate.WeekendRate,
                    IsIncluded = sourceRate.IsIncluded
                });
            }
        }
        await _db.SaveChangesAsync();

        return newCard;
    }

    public async Task DeleteAsync(int id)
    {
        var rateCard = await _db.RateCards
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new InvalidOperationException($"Rate card {id} not found");

        foreach (var season in rateCard.Seasons)
        {
            _db.RoomRates.RemoveRange(season.Rates);
        }

        _db.RateSeasons.RemoveRange(rateCard.Seasons);
        _db.RateCards.Remove(rateCard);
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Status Changes

    public async Task<ActivateResult> ActivateAsync(int id, bool forceOverlap = false)
    {
        var rateCard = await _db.RateCards
            .Include(r => r.Seasons)
            .Include(r => r.InventoryItem)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new InvalidOperationException($"Rate card {id} not found");

        // Get agency settings for rules
        var settings = await _db.AgencySettings.FirstOrDefaultAsync() ?? new AgencySettings();
        
        // Rule: Must have at least one season
        if (!rateCard.Seasons.Any())
        {
            return ActivateResult.Error("Cannot activate - add at least one season first");
        }

        // Rule: Check if validity dates are required
        if (settings.RateCardRequireValidityDates)
        {
            if (!rateCard.ValidFrom.HasValue || !rateCard.ValidTo.HasValue)
            {
                return ActivateResult.Error("Cannot activate - validity dates (Valid From and Valid To) are required");
            }
        }

        // Rule: Single active mode - archive others
        if (settings.RateCardActivationMode == RateCardActivationMode.SingleActive)
        {
            var otherActive = await _db.RateCards
                .Where(r => r.InventoryItemId == rateCard.InventoryItemId && r.Id != id && r.Status == RateCardStatus.Active)
                .ToListAsync();

            foreach (var other in otherActive)
            {
                other.Status = RateCardStatus.Archived;
                other.UpdatedAt = DateTime.UtcNow;
            }
        }
        // Rule: Multiple active mode - check for date overlap
        else if (settings.RateCardActivationMode == RateCardActivationMode.MultipleActive && 
                 settings.RateCardOverlapHandling != DateOverlapHandling.Allow &&
                 !forceOverlap)
        {
            var overlappingCard = await CheckDateOverlapAsync(rateCard);
            
            if (overlappingCard != null)
            {
                var message = $"Date range overlaps with \"{overlappingCard.Name}\" ({overlappingCard.ValidFrom:d} - {overlappingCard.ValidTo:d})";
                
                if (settings.RateCardOverlapHandling == DateOverlapHandling.Block)
                {
                    return ActivateResult.Error(message);
                }
                else // Warn
                {
                    return ActivateResult.Warning(message, overlappingCard.Name);
                }
            }
        }

        rateCard.Status = RateCardStatus.Active;
        rateCard.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        
        return ActivateResult.Success();
    }
    
    /// <summary>
    /// Checks if this rate card's date range overlaps with another active rate card for the same inventory item.
    /// Null dates are treated as infinite (always overlap).
    /// </summary>
    private async Task<RateCard?> CheckDateOverlapAsync(RateCard rateCard)
    {
        var otherActiveCards = await _db.RateCards
            .Where(r => r.InventoryItemId == rateCard.InventoryItemId && 
                       r.Id != rateCard.Id && 
                       r.Status == RateCardStatus.Active)
            .ToListAsync();

        foreach (var other in otherActiveCards)
        {
            // If either card has null dates, treat as overlapping (null = infinite)
            if (!rateCard.ValidFrom.HasValue || !rateCard.ValidTo.HasValue ||
                !other.ValidFrom.HasValue || !other.ValidTo.HasValue)
            {
                return other;
            }
            
            // Check for date range overlap: A overlaps B if A.Start <= B.End AND A.End >= B.Start
            if (rateCard.ValidFrom <= other.ValidTo && rateCard.ValidTo >= other.ValidFrom)
            {
                return other;
            }
        }

        return null;
    }

    public async Task ArchiveAsync(int id)
    {
        var rateCard = await _db.RateCards.FindAsync(id)
            ?? throw new InvalidOperationException($"Rate card {id} not found");

        rateCard.Status = RateCardStatus.Archived;
        rateCard.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task SetDraftAsync(int id)
    {
        var rateCard = await _db.RateCards.FindAsync(id)
            ?? throw new InvalidOperationException($"Rate card {id} not found");

        rateCard.Status = RateCardStatus.Draft;
        rateCard.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Season Operations

    public async Task<bool> HasOverlappingSeasonsAsync(int rateCardId, int seasonId, DateOnly startDate, DateOnly endDate)
    {
        return await _db.RateSeasons
            .Where(s => s.RateCardId == rateCardId && s.Id != seasonId)
            .Where(s => s.StartDate <= endDate && s.EndDate >= startDate)
            .AnyAsync();
    }

    public async Task<RateSeason> CreateSeasonAsync(RateSeason model)
    {
        var maxOrder = await _db.RateSeasons
            .Where(s => s.RateCardId == model.RateCardId)
            .MaxAsync(s => (int?)s.SortOrder) ?? 0;
        model.SortOrder = maxOrder + 1;

        _db.RateSeasons.Add(model);
        await _db.SaveChangesAsync();

        // Get the rate card to check inventory type
        var rateCard = await _db.RateCards
            .Include(r => r.InventoryItem)
            .FirstOrDefaultAsync(r => r.Id == model.RateCardId);
        
        // Create rates based on inventory type
        if (rateCard?.InventoryItem?.Type == InventoryType.Hotel)
        {
            var roomTypes = await _db.RoomTypes.Where(r => r.IsActive).ToListAsync();
            foreach (var rt in roomTypes)
            {
                _db.RoomRates.Add(new RoomRate
                {
                    RateSeasonId = model.Id,
                    RoomTypeId = rt.Id,
                    WeekdayRate = 0,
                    IsIncluded = true
                });
            }
        }
        else
        {
            var inventoryType = rateCard?.InventoryItem?.Type ?? InventoryType.Other;
            var categories = await _db.RateCategories
                .Where(c => c.ForType == inventoryType && c.IsActive)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            // Non-hotel rates don't conceptually need a room type, but the schema requires one.
            // Ensure we have a stable placeholder without assuming a specific seeded ID.
            var roomTypeId = await _db.RoomTypes
                .OrderBy(rt => rt.SortOrder)
                .Select(rt => rt.Id)
                .FirstOrDefaultAsync();

            if (roomTypeId <= 0)
            {
                var generic = new RoomType
                {
                    Code = "GEN",
                    Name = "Generic",
                    Description = "System placeholder for non-hotel rate cards",
                    SortOrder = 999,
                    IsActive = true
                };
                _db.RoomTypes.Add(generic);
                await _db.SaveChangesAsync();
                roomTypeId = generic.Id;
            }
            
            foreach (var category in categories)
            {
                _db.RoomRates.Add(new RoomRate
                {
                    RateSeasonId = model.Id,
                    RoomTypeId = roomTypeId,
                    RateCategoryId = category.Id,
                    WeekdayRate = 0,
                    IsIncluded = true
                });
            }
        }
        await _db.SaveChangesAsync();

        await UpdateRateCardTimestampAsync(model.RateCardId);

        return model;
    }

    public async Task UpdateSeasonAsync(RateSeason model)
    {
        var season = await _db.RateSeasons.FindAsync(model.Id)
            ?? throw new InvalidOperationException($"Season {model.Id} not found");

        season.Name = model.Name;
        season.StartDate = model.StartDate;
        season.EndDate = model.EndDate;
        season.Notes = model.Notes;
        season.IsBlackout = model.IsBlackout;

        await _db.SaveChangesAsync();
        await UpdateRateCardTimestampAsync(season.RateCardId);
    }

    public async Task DeleteSeasonAsync(int id)
    {
        var season = await _db.RateSeasons
            .Include(s => s.Rates)
            .FirstOrDefaultAsync(s => s.Id == id)
            ?? throw new InvalidOperationException($"Season {id} not found");

        var rateCardId = season.RateCardId;

        _db.RoomRates.RemoveRange(season.Rates);
        _db.RateSeasons.Remove(season);
        await _db.SaveChangesAsync();

        await UpdateRateCardTimestampAsync(rateCardId);
    }

    #endregion

    #region Rate Operations

    public async Task UpdateRateFieldAsync(int seasonId, int roomTypeId, string field, decimal? value)
    {
        var rate = await _db.RoomRates
            .FirstOrDefaultAsync(r => r.RateSeasonId == seasonId && r.RoomTypeId == roomTypeId);

        if (rate == null)
        {
            rate = new RoomRate
            {
                RateSeasonId = seasonId,
                RoomTypeId = roomTypeId,
                WeekdayRate = 0
            };
            _db.RoomRates.Add(rate);
        }

        if (field == "weekday")
        {
            rate.WeekdayRate = value ?? 0;
        }
        else if (field == "weekend")
        {
            rate.WeekendRate = value;
        }

        await _db.SaveChangesAsync();
        await UpdateRateCardTimestampFromSeasonAsync(seasonId);
    }

    public async Task UpdateSimpleRateAsync(int seasonId, int? rateCategoryId, decimal rate)
    {
        RoomRate? existingRate;
        
        if (rateCategoryId.HasValue)
        {
            existingRate = await _db.RoomRates
                .FirstOrDefaultAsync(r => r.RateSeasonId == seasonId && r.RateCategoryId == rateCategoryId);
        }
        else
        {
            existingRate = await _db.RoomRates
                .FirstOrDefaultAsync(r => r.RateSeasonId == seasonId);
        }

        if (existingRate == null)
        {
            var firstRoomType = await _db.RoomTypes.FirstOrDefaultAsync()
                ?? throw new InvalidOperationException("No room types configured");
            
            existingRate = new RoomRate
            {
                RateSeasonId = seasonId,
                RoomTypeId = firstRoomType.Id,
                RateCategoryId = rateCategoryId,
                WeekdayRate = rate,
                IsIncluded = true
            };
            _db.RoomRates.Add(existingRate);
        }
        else
        {
            existingRate.WeekdayRate = rate;
        }

        await _db.SaveChangesAsync();
        await UpdateRateCardTimestampFromSeasonAsync(seasonId);
    }

    public async Task ToggleRoomIncludedAsync(int rateCardId, int roomTypeId)
    {
        var rates = await _db.RoomRates
            .Include(r => r.Season)
            .Where(r => r.Season!.RateCardId == rateCardId && r.RoomTypeId == roomTypeId)
            .ToListAsync();

        var anyIncluded = rates.Any(r => r.IsIncluded);
        var newValue = !anyIncluded;

        foreach (var rate in rates)
        {
            rate.IsIncluded = newValue;
        }

        if (!rates.Any())
        {
            var seasons = await _db.RateSeasons
                .Where(s => s.RateCardId == rateCardId)
                .ToListAsync();

            foreach (var season in seasons)
            {
                _db.RoomRates.Add(new RoomRate
                {
                    RateSeasonId = season.Id,
                    RoomTypeId = roomTypeId,
                    WeekdayRate = 0,
                    IsIncluded = true
                });
            }
        }

        await _db.SaveChangesAsync();
        await UpdateRateCardTimestampAsync(rateCardId);
    }

    public async Task ToggleRateIncludedAsync(int seasonId, int rateCategoryId)
    {
        var rate = await _db.RoomRates
            .FirstOrDefaultAsync(r => r.RateSeasonId == seasonId && r.RateCategoryId == rateCategoryId);

        if (rate == null)
        {
            var placeholderRoomType = await _db.RoomTypes.FirstOrDefaultAsync();
            rate = new RoomRate
            {
                RateSeasonId = seasonId,
                RoomTypeId = placeholderRoomType?.Id ?? 1,
                RateCategoryId = rateCategoryId,
                WeekdayRate = 0,
                IsIncluded = true
            };
            _db.RoomRates.Add(rate);
        }
        else
        {
            rate.IsIncluded = !rate.IsIncluded;
        }

        await _db.SaveChangesAsync();
        await UpdateRateCardTimestampFromSeasonAsync(seasonId);
    }

    #endregion

    #region Private Helpers

    private async Task UpdateRateCardTimestampAsync(int rateCardId)
    {
        var rateCard = await _db.RateCards.FindAsync(rateCardId);
        if (rateCard != null)
        {
            rateCard.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    private async Task UpdateRateCardTimestampFromSeasonAsync(int seasonId)
    {
        var season = await _db.RateSeasons.FindAsync(seasonId);
        if (season != null)
        {
            await UpdateRateCardTimestampAsync(season.RateCardId);
        }
    }

    #endregion
}

/// <summary>
/// Result of a rate card activation attempt.
/// </summary>
public class ActivateResult
{
    public bool IsSuccess { get; init; }
    public bool IsWarning { get; init; }
    public string? Message { get; init; }
    public string? OverlappingCardName { get; init; }
    
    public static ActivateResult Success() => new() { IsSuccess = true };
    
    public static ActivateResult Error(string message) => new() 
    { 
        IsSuccess = false, 
        Message = message 
    };
    
    public static ActivateResult Warning(string message, string? overlappingCardName = null) => new() 
    { 
        IsSuccess = true, 
        IsWarning = true, 
        Message = message,
        OverlappingCardName = overlappingCardName
    };
}
