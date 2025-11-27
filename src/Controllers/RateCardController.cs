using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Events;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Controllers;

public class RateCardController : SwapController
{
    private readonly AppDbContext _context;

    public RateCardController(AppDbContext context)
    {
        _context = context;
    }

    // ===== LIST VIEW =====
    
    [HttpGet]
    public async Task<IActionResult> Index(string? type = null, int? itemId = null, RateCardStatus? status = null, string? search = null)
    {
        ViewData["InventoryItems"] = await _context.InventoryItems
            .OrderBy(x => x.Type)
            .ThenBy(x => x.Name)
            .ToListAsync();
        
        ViewData["SelectedType"] = type ?? "";  // Empty string means "All Types"
        ViewData["SelectedItemId"] = itemId;
        ViewData["SelectedStatus"] = status;
        ViewData["SearchTerm"] = search;
        
        return SwapView();
    }

    [HttpGet]
    public async Task<IActionResult> RateCardList(string? type = null, int? itemId = null, RateCardStatus? status = null, string? search = null, int page = 1, int pageSize = 12)
    {
        var query = _context.RateCards
            .Include(r => r.InventoryItem)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons)
            .AsQueryable();

        // Filter by type if specified (empty/null = All Types)
        if (!string.IsNullOrEmpty(type) && Enum.TryParse<InventoryType>(type, out var inventoryType))
        {
            query = query.Where(r => r.InventoryItem != null && r.InventoryItem.Type == inventoryType);
        }

        if (itemId.HasValue)
        {
            query = query.Where(r => r.InventoryItemId == itemId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        // Search filter - search in Name, Notes, and InventoryItem Name
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(r => 
                r.Name.ToLower().Contains(term) || 
                (r.Notes != null && r.Notes.ToLower().Contains(term)) ||
                (r.InventoryItem != null && r.InventoryItem.Name.ToLower().Contains(term)));
        }

        var orderedQuery = query
            .OrderByDescending(r => r.Status == RateCardStatus.Active)
            .ThenByDescending(r => r.UpdatedAt);

        var paginatedList = await PaginatedList<RateCard>.CreateAsync(orderedQuery, page, pageSize);

        ViewData["CurrentPage"] = paginatedList.PageIndex;
        ViewData["TotalPages"] = paginatedList.TotalPages;
        ViewData["TotalCount"] = paginatedList.TotalCount;
        ViewData["SearchTerm"] = search;
        ViewData["SelectedType"] = type;
        ViewData["SelectedItemId"] = itemId;
        ViewData["SelectedStatus"] = status;

        return PartialView("_RateCardList", paginatedList.ToList());
    }

    // ===== CREATE =====
    
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadFormDropdowns();
        return PartialView("_CreateModal", new RateCard { Name = "", ContractCurrency = "ZAR" });
    }

    [HttpPost]
    public async Task<IActionResult> Create(RateCard model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse().WithErrorToast("Name is required").Build();
        }

        if (model.InventoryItemId <= 0)
        {
            return SwapResponse().WithErrorToast("Please select a hotel").Build();
        }

        model.CreatedAt = DateTime.UtcNow;
        model.UpdatedAt = DateTime.UtcNow;
        model.Status = RateCardStatus.Draft;

        _context.RateCards.Add(model);
        await _context.SaveChangesAsync();

        // Redirect to the editor
        return SwapResponse()
            .WithTrigger(AppEvents.Ratecard.Created)
            .WithRedirect($"/RateCard/Edit/{model.Id}")
            .Build();
    }

    // ===== EDIT (Grid Editor) =====
    
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var rateCard = await _context.RateCards
            .Include(r => r.InventoryItem)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RoomType)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.MealPlan)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rateCard == null)
        {
            return NotFound();
        }

        // Load room types and meal plans for the grid
        ViewData["RoomTypes"] = await _context.RoomTypes
            .Where(r => r.IsActive)
            .OrderBy(r => r.SortOrder)
            .ToListAsync();

        ViewData["MealPlans"] = await _context.MealPlans
            .Where(m => m.IsActive)
            .OrderBy(m => m.SortOrder)
            .ToListAsync();

        ViewData["Currencies"] = await _context.Currencies
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();

        return SwapView(rateCard);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateDetails(int id, string name, string contractCurrency, int? defaultMealPlanId, DateOnly? validFrom, DateOnly? validTo, string? notes)
    {
        var rateCard = await _context.RateCards.FindAsync(id);
        if (rateCard == null) return NotFound();

        rateCard.Name = name;
        rateCard.ContractCurrency = contractCurrency;
        rateCard.DefaultMealPlanId = defaultMealPlanId;
        rateCard.ValidFrom = validFrom;
        rateCard.ValidTo = validTo;
        rateCard.Notes = notes;
        rateCard.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return SwapEvent(AppEvents.Ratecard.Updated).Build();
    }

    // ===== SEASONS =====
    
    [HttpGet]
    public async Task<IActionResult> RateGrid(int id)
    {
        var rateCard = await _context.RateCards
            .Include(r => r.InventoryItem)
            .Include(r => r.Seasons.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RoomType)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RateCategory)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rateCard == null) return NotFound();

        // For Hotels, use the full room type grid
        if (rateCard.InventoryItem?.Type == InventoryType.Hotel)
        {
            ViewData["RoomTypes"] = await _context.RoomTypes
                .Where(r => r.IsActive)
                .OrderBy(r => r.SortOrder)
                .ToListAsync();

            return PartialView("_RateGrid", rateCard);
        }
        
        // For non-hotel types, get the appropriate rate categories
        var inventoryType = rateCard.InventoryItem?.Type ?? InventoryType.Other;
        ViewData["RateCategories"] = await _context.RateCategories
            .Where(c => c.ForType == inventoryType && c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();
        
        return PartialView("_RateGridSimple", rateCard);
    }

    [HttpGet]
    public async Task<IActionResult> CreateSeason(int rateCardId)
    {
        var rateCard = await _context.RateCards
            .Include(r => r.InventoryItem)
            .FirstOrDefaultAsync(r => r.Id == rateCardId);
        
        ViewData["InventoryType"] = rateCard?.InventoryItem?.Type ?? InventoryType.Other;
        
        var season = new RateSeason
        {
            RateCardId = rateCardId,
            Name = "",
            StartDate = DateOnly.FromDateTime(DateTime.Today),
            EndDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(1))
        };
        return PartialView("_SeasonModal", season);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSeason(RateSeason model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse().WithErrorToast("Season name is required").Build();
        }

        if (model.EndDate <= model.StartDate)
        {
            return SwapResponse().WithErrorToast("End date must be after start date").Build();
        }

        // Check for overlapping seasons
        var overlapping = await _context.RateSeasons
            .Where(s => s.RateCardId == model.RateCardId && s.Id != model.Id)
            .Where(s => s.StartDate <= model.EndDate && s.EndDate >= model.StartDate)
            .AnyAsync();

        if (overlapping)
        {
            return SwapResponse().WithErrorToast("Season dates overlap with an existing season").Build();
        }

        var maxOrder = await _context.RateSeasons
            .Where(s => s.RateCardId == model.RateCardId)
            .MaxAsync(s => (int?)s.SortOrder) ?? 0;
        model.SortOrder = maxOrder + 1;

        _context.RateSeasons.Add(model);
        await _context.SaveChangesAsync();

        // Get the rate card to check inventory type
        var rateCard = await _context.RateCards
            .Include(r => r.InventoryItem)
            .FirstOrDefaultAsync(r => r.Id == model.RateCardId);
        
        // For Hotels: Create empty rates for all active room types
        // For other types: Create rates for all active rate categories of that type
        if (rateCard?.InventoryItem?.Type == InventoryType.Hotel)
        {
            var roomTypes = await _context.RoomTypes.Where(r => r.IsActive).ToListAsync();
            foreach (var rt in roomTypes)
            {
                _context.RoomRates.Add(new RoomRate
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
            // For non-hotels, create rates for all active rate categories of that type
            var inventoryType = rateCard?.InventoryItem?.Type ?? InventoryType.Other;
            var categories = await _context.RateCategories
                .Where(c => c.ForType == inventoryType && c.IsActive)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();
            
            // Get a placeholder room type (required by FK constraint)
            var placeholderRoomType = await _context.RoomTypes.FirstOrDefaultAsync();
            var roomTypeId = placeholderRoomType?.Id ?? 1;
            
            foreach (var category in categories)
            {
                _context.RoomRates.Add(new RoomRate
                {
                    RateSeasonId = model.Id,
                    RoomTypeId = roomTypeId,      // Placeholder - not displayed for non-hotels
                    RateCategoryId = category.Id, // The actual category
                    WeekdayRate = 0,
                    IsIncluded = true
                });
            }
        }
        await _context.SaveChangesAsync();

        // Update parent rate card timestamp
        if (rateCard != null)
        {
            rateCard.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return SwapEvent(AppEvents.Ratecard.Season.Added).Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditSeason(int id)
    {
        var season = await _context.RateSeasons
            .Include(s => s.RateCard)
                .ThenInclude(r => r!.InventoryItem)
            .FirstOrDefaultAsync(s => s.Id == id);
        if (season == null) return NotFound();
        
        ViewData["InventoryType"] = season.RateCard?.InventoryItem?.Type ?? InventoryType.Other;
        
        return PartialView("_SeasonModal", season);
    }

    [HttpPost]
    public async Task<IActionResult> EditSeason(RateSeason model)
    {
        var season = await _context.RateSeasons.FindAsync(model.Id);
        if (season == null) return NotFound();

        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse().WithErrorToast("Season name is required").Build();
        }

        if (model.EndDate <= model.StartDate)
        {
            return SwapResponse().WithErrorToast("End date must be after start date").Build();
        }

        // Check for overlapping seasons (excluding self)
        var overlapping = await _context.RateSeasons
            .Where(s => s.RateCardId == season.RateCardId && s.Id != model.Id)
            .Where(s => s.StartDate <= model.EndDate && s.EndDate >= model.StartDate)
            .AnyAsync();

        if (overlapping)
        {
            return SwapResponse().WithErrorToast("Season dates overlap with an existing season").Build();
        }

        season.Name = model.Name;
        season.StartDate = model.StartDate;
        season.EndDate = model.EndDate;
        season.Notes = model.Notes;
        season.IsBlackout = model.IsBlackout;

        await _context.SaveChangesAsync();

        return SwapEvent(AppEvents.Ratecard.Season.Updated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteSeason(int id)
    {
        var season = await _context.RateSeasons
            .Include(s => s.Rates)
            .FirstOrDefaultAsync(s => s.Id == id);
        
        if (season == null) return NotFound();

        var rateCardId = season.RateCardId;

        _context.RoomRates.RemoveRange(season.Rates);
        _context.RateSeasons.Remove(season);
        await _context.SaveChangesAsync();

        // Update parent timestamp
        var rateCard = await _context.RateCards.FindAsync(rateCardId);
        if (rateCard != null)
        {
            rateCard.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return SwapEvent(AppEvents.Ratecard.Season.Deleted).Build();
    }

    // ===== RATES (Cell Updates) =====

    [HttpPost]
    public async Task<IActionResult> ToggleRoomIncluded(int id, int roomTypeId)
    {
        // Get all room rates for this rate card and room type
        var rates = await _context.RoomRates
            .Include(r => r.Season)
            .Where(r => r.Season!.RateCardId == id && r.RoomTypeId == roomTypeId)
            .ToListAsync();

        // Determine current state (if any rate is included, toggle all to excluded, and vice versa)
        var anyIncluded = rates.Any(r => r.IsIncluded);
        var newValue = !anyIncluded;

        foreach (var rate in rates)
        {
            rate.IsIncluded = newValue;
        }

        // If no rates exist yet for this room type, we need to create them
        if (!rates.Any())
        {
            var seasons = await _context.RateSeasons
                .Where(s => s.RateCardId == id)
                .ToListAsync();

            foreach (var season in seasons)
            {
                _context.RoomRates.Add(new RoomRate
                {
                    RateSeasonId = season.Id,
                    RoomTypeId = roomTypeId,
                    WeekdayRate = 0,
                    IsIncluded = true  // First toggle creates as included
                });
            }
        }

        await _context.SaveChangesAsync();

        // Update parent timestamp
        var rateCard = await _context.RateCards.FindAsync(id);
        if (rateCard != null)
        {
            rateCard.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return SwapEvent(AppEvents.Ratecard.Season.Updated).Build();  // Refresh grid
    }

    /// <summary>
    /// Toggle included status for a rate category rate (non-hotel types)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ToggleRateIncluded(int seasonId, int rateCategoryId)
    {
        var rate = await _context.RoomRates
            .Include(r => r.Season)
            .FirstOrDefaultAsync(r => r.RateSeasonId == seasonId && r.RateCategoryId == rateCategoryId);

        if (rate == null)
        {
            // Create new rate if it doesn't exist
            var placeholderRoomType = await _context.RoomTypes.FirstOrDefaultAsync();
            rate = new RoomRate
            {
                RateSeasonId = seasonId,
                RoomTypeId = placeholderRoomType?.Id ?? 1,
                RateCategoryId = rateCategoryId,
                WeekdayRate = 0,
                IsIncluded = true
            };
            _context.RoomRates.Add(rate);
        }
        else
        {
            rate.IsIncluded = !rate.IsIncluded;
        }

        await _context.SaveChangesAsync();

        // Update parent timestamp
        var season = await _context.RateSeasons.FindAsync(seasonId);
        if (season != null)
        {
            var rateCard = await _context.RateCards.FindAsync(season.RateCardId);
            if (rateCard != null)
            {
                rateCard.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        return SwapEvent(AppEvents.Ratecard.Rate.Changed).Build();
    }
    
    [HttpPost]
    public async Task<IActionResult> UpdateRateField(int seasonId, int roomTypeId, string field, decimal? value)
    {
        var rate = await _context.RoomRates
            .FirstOrDefaultAsync(r => r.RateSeasonId == seasonId && r.RoomTypeId == roomTypeId);

        if (rate == null)
        {
            // Create new rate
            rate = new RoomRate
            {
                RateSeasonId = seasonId,
                RoomTypeId = roomTypeId,
                WeekdayRate = 0
            };
            _context.RoomRates.Add(rate);
        }

        // Update only the specific field
        if (field == "weekday")
        {
            rate.WeekdayRate = value ?? 0;
        }
        else if (field == "weekend")
        {
            rate.WeekendRate = value;
        }

        await _context.SaveChangesAsync();

        // Update parent rate card timestamp
        var season = await _context.RateSeasons.FindAsync(seasonId);
        if (season != null)
        {
            var rateCard = await _context.RateCards.FindAsync(season.RateCardId);
            if (rateCard != null)
            {
                rateCard.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        return SwapEvent(AppEvents.Ratecard.Rate.Changed).Build();
    }

    /// <summary>
    /// Updates a single rate for non-hotel inventory types (category-based grid)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> UpdateSimpleRate(int seasonId, int? rateCategoryId, decimal rate)
    {
        RoomRate? existingRate;
        
        if (rateCategoryId.HasValue)
        {
            // Find rate by season and category
            existingRate = await _context.RoomRates
                .FirstOrDefaultAsync(r => r.RateSeasonId == seasonId && r.RateCategoryId == rateCategoryId);
        }
        else
        {
            // Legacy: Get the first rate for this season (backward compatibility)
            existingRate = await _context.RoomRates
                .FirstOrDefaultAsync(r => r.RateSeasonId == seasonId);
        }

        if (existingRate == null)
        {
            // Create new rate using first room type as placeholder
            var firstRoomType = await _context.RoomTypes.FirstOrDefaultAsync();
            if (firstRoomType == null)
            {
                return SwapResponse().WithErrorToast("No room types configured").Build();
            }
            
            existingRate = new RoomRate
            {
                RateSeasonId = seasonId,
                RoomTypeId = firstRoomType.Id,
                RateCategoryId = rateCategoryId,
                WeekdayRate = rate,
                IsIncluded = true
            };
            _context.RoomRates.Add(existingRate);
        }
        else
        {
            existingRate.WeekdayRate = rate;
        }

        await _context.SaveChangesAsync();

        // Update parent rate card timestamp
        var season = await _context.RateSeasons.FindAsync(seasonId);
        if (season != null)
        {
            var rateCard = await _context.RateCards.FindAsync(season.RateCardId);
            if (rateCard != null)
            {
                rateCard.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        return SwapEvent(AppEvents.Ratecard.Rate.Changed).Build();
    }

    [HttpPost]
    [Obsolete("Use UpdateRateField instead")]
    public async Task<IActionResult> UpdateRate(int seasonId, int roomTypeId, decimal weekdayRate, decimal? weekendRate)
    {
        var rate = await _context.RoomRates
            .FirstOrDefaultAsync(r => r.RateSeasonId == seasonId && r.RoomTypeId == roomTypeId);

        if (rate == null)
        {
            // Create new rate
            rate = new RoomRate
            {
                RateSeasonId = seasonId,
                RoomTypeId = roomTypeId,
                WeekdayRate = weekdayRate,
                WeekendRate = weekendRate
            };
            _context.RoomRates.Add(rate);
        }
        else
        {
            rate.WeekdayRate = weekdayRate;
            rate.WeekendRate = weekendRate;
        }

        await _context.SaveChangesAsync();

        // Update parent rate card timestamp
        var season = await _context.RateSeasons.FindAsync(seasonId);
        if (season != null)
        {
            var rateCard = await _context.RateCards.FindAsync(season.RateCardId);
            if (rateCard != null)
            {
                rateCard.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        return SwapEvent(AppEvents.Ratecard.Rate.Changed).Build();
    }

    // ===== STATUS CHANGES =====
    
    [HttpPost]
    public async Task<IActionResult> Activate(int id)
    {
        var rateCard = await _context.RateCards
            .Include(r => r.Seasons)
            .FirstOrDefaultAsync(r => r.Id == id);
        
        if (rateCard == null) return NotFound();

        if (!rateCard.Seasons.Any())
        {
            return SwapResponse().WithErrorToast("Cannot activate - add at least one season first").Build();
        }

        // Deactivate other rate cards for the same hotel
        var otherActive = await _context.RateCards
            .Where(r => r.InventoryItemId == rateCard.InventoryItemId && r.Id != id && r.Status == RateCardStatus.Active)
            .ToListAsync();

        foreach (var other in otherActive)
        {
            other.Status = RateCardStatus.Archived;
        }

        rateCard.Status = RateCardStatus.Active;
        rateCard.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return SwapEvent(AppEvents.Ratecard.Activated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> Archive(int id)
    {
        var rateCard = await _context.RateCards.FindAsync(id);
        if (rateCard == null) return NotFound();

        rateCard.Status = RateCardStatus.Archived;
        rateCard.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return SwapEvent(AppEvents.Ratecard.Archived).Build();
    }

    [HttpPost]
    public async Task<IActionResult> SetDraft(int id)
    {
        var rateCard = await _context.RateCards.FindAsync(id);
        if (rateCard == null) return NotFound();

        rateCard.Status = RateCardStatus.Draft;
        rateCard.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return SwapEvent(AppEvents.Ratecard.Updated).Build();
    }

    // ===== DELETE =====
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var rateCard = await _context.RateCards
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rateCard == null) return NotFound();

        // Remove all rates first
        foreach (var season in rateCard.Seasons)
        {
            _context.RoomRates.RemoveRange(season.Rates);
        }

        _context.RateSeasons.RemoveRange(rateCard.Seasons);
        _context.RateCards.Remove(rateCard);
        await _context.SaveChangesAsync();

        return SwapResponse()
            .WithTrigger(AppEvents.Ratecard.Deleted)
            .WithRedirect("/RateCard")
            .Build();
    }

    // ===== DUPLICATE =====
    
    [HttpPost]
    public async Task<IActionResult> Duplicate(int id)
    {
        var source = await _context.RateCards
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (source == null) return NotFound();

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

        _context.RateCards.Add(newCard);
        await _context.SaveChangesAsync();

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
            _context.RateSeasons.Add(newSeason);
            await _context.SaveChangesAsync();

            foreach (var sourceRate in sourceSeason.Rates)
            {
                _context.RoomRates.Add(new RoomRate
                {
                    RateSeasonId = newSeason.Id,
                    RoomTypeId = sourceRate.RoomTypeId,
                    MealPlanId = sourceRate.MealPlanId,
                    WeekdayRate = sourceRate.WeekdayRate,
                    WeekendRate = sourceRate.WeekendRate
                });
            }
        }
        await _context.SaveChangesAsync();

        return SwapResponse()
            .WithTrigger(AppEvents.Ratecard.Created)
            .WithSuccessToast("Rate card duplicated!")
            .Build();
    }

    // ===== HELPERS =====
    
    private async Task LoadFormDropdowns()
    {
        ViewData["InventoryItems"] = await _context.InventoryItems
            .OrderBy(x => x.Type)
            .ThenBy(x => x.Name)
            .ToListAsync();

        ViewData["MealPlans"] = await _context.MealPlans
            .Where(m => m.IsActive)
            .OrderBy(m => m.SortOrder)
            .ToListAsync();

        ViewData["Currencies"] = await _context.Currencies
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();
    }
}
