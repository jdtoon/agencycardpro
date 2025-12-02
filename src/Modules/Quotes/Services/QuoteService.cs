using AgencyCardPro.Data;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using AgencyCardPro.Services;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Quotes.Services;

public interface IQuoteService
{
    Task<List<Quote>> GetAllQuotesAsync();
    Task<QuotePaginationDto> GetPaginatedQuotesAsync(QuoteFilterDto filter, int page = 1);
    Task<Quote?> GetQuoteByIdAsync(int id);
    Task<Quote?> GetQuoteWithDetailsAsync(int id);
    Task<List<RateCardSelectorDto>> GetRateCardsForSelectorAsync(string? type = null, string? destination = null, string? search = null);
    Task<SelectedRateCardsViewModel> GetSelectedRateCardsAsync(List<int> rateCardIds, string groupBy, string? itemOverridesJson = null);
    Task<QuotePdfViewModel> BuildPreviewViewModelAsync(QuoteConfigDto config);
    Task<Quote> SaveQuoteAsync(QuoteConfigDto config, int? quoteId = null, string? referenceNumber = null);
    Task<Quote> UpdateStatusAsync(int id, QuoteStatus status);
    Task DeleteQuoteAsync(int id);
    Task<List<Currency>> GetActiveCurrenciesAsync();
    Task<List<string>> GetDistinctDestinationsAsync();
}

public class QuoteService : IQuoteService
{
    private readonly AppDbContext _db;
    private readonly IPricingService _pricing;

    public QuoteService(AppDbContext db, IPricingService pricing)
    {
        _db = db;
        _pricing = pricing;
    }

    public async Task<List<Quote>> GetAllQuotesAsync()
    {
        return await _db.Quotes
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.InventoryItem)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<QuotePaginationDto> GetPaginatedQuotesAsync(QuoteFilterDto filter, int page = 1)
    {
        var query = _db.Quotes
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.InventoryItem)
            .AsQueryable();

        // Filter by status
        if (!string.IsNullOrEmpty(filter.Status) && Enum.TryParse<QuoteStatus>(filter.Status, out var status))
        {
            query = query.Where(q => q.Status == status);
        }

        // Search filter - also search in linked Client's email
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.ToLower();
            query = query.Where(q => 
                q.ReferenceNumber.ToLower().Contains(term) ||
                (q.ClientName != null && q.ClientName.ToLower().Contains(term)) ||
                (q.ClientEmail != null && q.ClientEmail.ToLower().Contains(term)) ||
                (q.Client != null && q.Client.Email != null && q.Client.Email.ToLower().Contains(term)));
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);
        
        // Ensure page is within bounds
        page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

        var items = await query
            .OrderByDescending(q => q.CreatedAt)
            .Skip((page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(q => new QuoteListItemDto
            {
                Id = q.Id,
                ReferenceNumber = q.ReferenceNumber,
                ClientName = q.ClientName,
                // Fall back to Client.Email if Quote.ClientEmail is empty
                ClientEmail = !string.IsNullOrEmpty(q.ClientEmail) ? q.ClientEmail 
                    : (q.Client != null ? q.Client.Email : null),
                Status = q.Status,
                CreatedAt = q.CreatedAt,
                RateCardCount = q.QuoteRateCards.Count,
                FirstRateCardName = q.QuoteRateCards
                    .OrderBy(qrc => qrc.SortOrder)
                    .Select(qrc => qrc.RateCard!.InventoryItem!.Name)
                    .FirstOrDefault(),
                OutputCurrency = q.OutputCurrency
            })
            .ToListAsync();

        return new QuotePaginationDto
        {
            Items = items,
            PageIndex = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        };
    }

    public async Task<Quote?> GetQuoteByIdAsync(int id)
    {
        return await _db.Quotes
            .Include(q => q.QuoteRateCards)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<Quote?> GetQuoteWithDetailsAsync(int id)
    {
        return await _db.Quotes
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.InventoryItem)
                        .ThenInclude(i => i!.Destination)
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.DefaultMealPlan)
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.Seasons)
                        .ThenInclude(s => s.Rates)
                            .ThenInclude(r => r.RoomType)
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.Seasons)
                        .ThenInclude(s => s.Rates)
                            .ThenInclude(r => r.RateCategory)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<List<RateCardSelectorDto>> GetRateCardsForSelectorAsync(string? type = null, string? destination = null, string? search = null)
    {
        var query = _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons)
            .AsQueryable();

        // Filter by type
        if (!string.IsNullOrEmpty(type) && Enum.TryParse<InventoryType>(type, out var inventoryType))
        {
            query = query.Where(r => r.InventoryItem != null && r.InventoryItem.Type == inventoryType);
        }

        // Filter by destination
        if (!string.IsNullOrEmpty(destination))
        {
            query = query.Where(r => r.InventoryItem != null && 
                                     r.InventoryItem.Destination != null && 
                                     r.InventoryItem.Destination.Name == destination);
        }

        // Search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(r => 
                r.Name.ToLower().Contains(term) || 
                (r.InventoryItem != null && r.InventoryItem.Name.ToLower().Contains(term)));
        }

        var rateCards = await query
            .OrderBy(r => r.InventoryItem!.Type)
            .ThenBy(r => r.InventoryItem!.Name)
            .ThenBy(r => r.Name)
            .ToListAsync();

        return rateCards.Select(rc => new RateCardSelectorDto
        {
            Id = rc.Id,
            Name = rc.Name,
            Status = rc.Status,
            InventoryName = rc.InventoryItem?.Name ?? "Unknown",
            InventoryType = rc.InventoryItem?.Type ?? InventoryType.Hotel,
            DestinationName = rc.InventoryItem?.Destination?.Name,
            Rating = rc.InventoryItem?.Rating,
            ContractCurrency = rc.ContractCurrency,
            SeasonCount = rc.Seasons.Count,
            ValidFrom = rc.ValidFrom,
            ValidTo = rc.ValidTo,
            MealPlanName = rc.DefaultMealPlan?.Name
        }).ToList();
    }

    public async Task<SelectedRateCardsViewModel> GetSelectedRateCardsAsync(List<int> rateCardIds, string groupBy, string? itemOverridesJson = null)
    {
        if (!rateCardIds.Any())
        {
            return new SelectedRateCardsViewModel { GroupBy = groupBy };
        }

        // Parse item overrides
        var overrides = new Dictionary<int, ItemOverrideDto>();
        if (!string.IsNullOrWhiteSpace(itemOverridesJson) && itemOverridesJson != "{}")
        {
            try
            {
                overrides = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, ItemOverrideDto>>(itemOverridesJson) 
                            ?? new Dictionary<int, ItemOverrideDto>();
            }
            catch { }
        }

        var rateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Where(r => rateCardIds.Contains(r.Id))
            .ToListAsync();

        // Order by the list order (user's sort order)
        var orderedItems = rateCardIds
            .Select((id, index) => new { Id = id, SortOrder = index })
            .Join(rateCards, x => x.Id, rc => rc.Id, (x, rc) => new SelectedRateCardItemDto
            {
                Id = rc.Id,
                Name = rc.InventoryItem?.Name ?? rc.Name,
                Type = rc.InventoryItem?.Type ?? InventoryType.Hotel,
                Destination = rc.InventoryItem?.Destination?.Name,
                ContractCurrency = rc.ContractCurrency,
                SortOrder = x.SortOrder,
                HasOverride = overrides.ContainsKey(rc.Id) && overrides[rc.Id].HasAnyOverride
            })
            .OrderBy(x => x.SortOrder)
            .ToList();

        return new SelectedRateCardsViewModel
        {
            Items = orderedItems,
            GroupBy = groupBy
        };
    }

    public async Task<QuotePdfViewModel> BuildPreviewViewModelAsync(QuoteConfigDto config)
    {
        // Load selected rate cards with all related data
        var rateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Rates.Where(rate => rate.IsIncluded))
                    .ThenInclude(rate => rate.RoomType)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates.Where(rate => rate.IsIncluded))
                    .ThenInclude(rate => rate.RateCategory)
            .Where(r => config.RateCardIds.Contains(r.Id))
            .ToListAsync();

        // Load currency data for conversion
        var outputCurrency = await _db.Currencies.FirstOrDefaultAsync(c => c.Code == config.OutputCurrency);
        var baseCurrency = await _db.Currencies.FirstOrDefaultAsync(c => c.IsBaseCurrency);
        
        var currencySymbol = outputCurrency?.Symbol ?? "$";
        
        // Load agency settings for branding
        var agencySettings = await _db.AgencySettings.FirstOrDefaultAsync();

        // Build inventory groups based on GroupBy setting
        List<QuoteInventoryGroupDto> inventoryGroups;
        
        switch (config.GroupBy)
        {
            case "destination":
                inventoryGroups = GroupByDestination(rateCards, config, outputCurrency, baseCurrency);
                break;
            case "none":
                inventoryGroups = NoGrouping(rateCards, config, outputCurrency, baseCurrency);
                break;
            default: // "type"
                inventoryGroups = GroupByType(rateCards, config, outputCurrency, baseCurrency);
                break;
        }

        return new QuotePdfViewModel
        {
            ReferenceNumber = "PREVIEW", // Preview only, actual reference assigned on save
            ClientName = config.ClientName ?? "Valued Client",
            ClientEmail = config.ClientEmail,
            ClientPhone = config.ClientPhone,
            ValidUntil = config.ValidUntil,
            CreatedAt = DateTime.UtcNow,
            Notes = config.Notes,
            TemplateLayout = config.TemplateLayout,
            ShowImages = config.ShowImages,
            ShowMealPlan = config.ShowMealPlan,
            ShowFooter = config.ShowFooter,
            ShowRoomDescriptions = config.ShowRoomDescriptions,
            CurrencyCode = config.OutputCurrency,
            CurrencySymbol = currencySymbol,
            MarkupPercentage = config.MarkupPercentage,
            InventoryGroups = inventoryGroups,
            
            // Agency branding from settings
            AgencyName = agencySettings?.AgencyName ?? "Travel Agency",
            AgencyLogoUrl = agencySettings?.LogoUrl,
            AgencyAddress = agencySettings?.Address,
            AgencyPhone = agencySettings?.Phone,
            AgencyEmail = agencySettings?.Email,
            AgencyWebsite = agencySettings?.Website,
            AgencyFooterText = agencySettings?.PdfFooterText ?? "Terms & Conditions Apply. Rates are subject to availability.",
            PrimaryColor = agencySettings?.PrimaryColor ?? "#10B981"
        };
    }

    public async Task<Quote> SaveQuoteAsync(QuoteConfigDto config, int? quoteId = null, string? referenceNumber = null)
    {
        Quote quote;
        
        if (quoteId.HasValue)
        {
            // Update existing quote
            quote = await _db.Quotes
                .Include(q => q.QuoteRateCards)
                .FirstOrDefaultAsync(q => q.Id == quoteId)
                ?? throw new InvalidOperationException($"Quote {quoteId} not found");
            
            // Clear existing rate cards
            _db.QuoteRateCards.RemoveRange(quote.QuoteRateCards);
        }
        else
        {
            // Create new quote - referenceNumber should be provided by controller
            // Fall back to legacy random generation if not (shouldn't happen)
            #pragma warning disable CS0618
            quote = new Quote
            {
                ReferenceNumber = referenceNumber ?? Quote.GenerateReference(),
                ClientName = config.ClientName ?? "Client"
            };
            #pragma warning restore CS0618
            _db.Quotes.Add(quote);
        }

        // Update quote properties
        quote.ClientId = config.ClientId;
        quote.ClientName = config.ClientName ?? "Client";
        quote.ClientEmail = config.ClientEmail;
        quote.ClientPhone = config.ClientPhone;
        quote.ValidUntil = config.ValidUntil;
        quote.OutputCurrency = config.OutputCurrency;
        quote.MarkupPercentage = config.MarkupPercentage;
        quote.TemplateLayout = config.TemplateLayout;
        quote.GroupBy = config.GroupBy;
        quote.ShowImages = config.ShowImages;
        quote.ShowMealPlan = config.ShowMealPlan;
        quote.ShowFooter = config.ShowFooter;
        quote.ShowRoomDescriptions = config.ShowRoomDescriptions;
        quote.Notes = config.Notes;
        quote.InternalNotes = config.InternalNotes;
        quote.TravelStartDate = config.TravelStartDate;
        quote.TravelEndDate = config.TravelEndDate;
        quote.FilterByTravelDates = config.FilterByTravelDates;
        quote.ItemOverrides = config.ItemOverrides;
        quote.UpdatedAt = DateTime.UtcNow;

        // Add selected rate cards
        var sortOrder = 0;
        foreach (var rateCardId in config.RateCardIds)
        {
            quote.QuoteRateCards.Add(new QuoteRateCard
            {
                RateCardId = rateCardId,
                SortOrder = sortOrder++
            });
        }

        await _db.SaveChangesAsync();
        return quote;
    }

    public async Task DeleteQuoteAsync(int id)
    {
        var quote = await _db.Quotes.FindAsync(id)
            ?? throw new InvalidOperationException($"Quote {id} not found");
        
        _db.Quotes.Remove(quote);
        await _db.SaveChangesAsync();
    }

    public async Task<Quote> UpdateStatusAsync(int id, QuoteStatus status)
    {
        var quote = await _db.Quotes.FindAsync(id)
            ?? throw new InvalidOperationException($"Quote {id} not found");
        
        quote.Status = status;
        quote.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        
        return quote;
    }

    public async Task<List<Currency>> GetActiveCurrenciesAsync()
    {
        return await _db.Currencies
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();
    }

    public async Task<List<string>> GetDistinctDestinationsAsync()
    {
        return await _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Where(r => r.InventoryItem != null && 
                       r.InventoryItem.Destination != null &&
                       !string.IsNullOrEmpty(r.InventoryItem.Destination.Name))
            .Select(r => r.InventoryItem!.Destination!.Name)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync();
    }

    // ===== PRIVATE HELPERS =====

    private QuoteItemDto MapToQuoteItem(RateCard rc, QuoteConfigDto config, Currency? outputCurrency, Currency? baseCurrency)
    {
        // Get per-item override if exists
        var overrides = config.GetItemOverrides();
        var itemOverride = overrides.TryGetValue(rc.Id, out var ovr) ? ovr : null;
        
        var item = new QuoteItemDto
        {
            RateCardId = rc.Id,
            Name = itemOverride?.DisplayName ?? rc.InventoryItem?.Name ?? "Unknown",
            Destination = rc.InventoryItem?.Destination?.Name,
            ImageUrl = rc.InventoryItem?.ImageUrl,
            Rating = rc.InventoryItem?.Rating,
            MealPlan = rc.DefaultMealPlan?.Name,
            MealPlanCode = rc.DefaultMealPlan?.Code,
            Type = rc.InventoryItem?.Type ?? InventoryType.Hotel,
            ContractCurrency = rc.ContractCurrency,
            Notes = rc.Notes,
            // Per-item customization
            ItemNotes = itemOverride?.Notes,
            CustomMarkup = itemOverride?.Markup,
            HasOverride = itemOverride?.HasAnyOverride ?? false
        };

        // Use item-specific markup if set, otherwise use quote default
        var markupPercent = itemOverride?.Markup ?? config.MarkupPercentage;
        var contractCurrency = rc.ContractCurrency;
        var outputCurrencyCode = config.OutputCurrency;

        if (item.Type == InventoryType.Hotel)
        {
            MapHotelRates(rc, contractCurrency, outputCurrencyCode, markupPercent, item, config, itemOverride);
        }
        else
        {
            MapCategoryRates(rc, contractCurrency, outputCurrencyCode, markupPercent, item, config, itemOverride);
        }

        return item;
    }

    private void MapHotelRates(RateCard rc, string contractCurrency, string outputCurrency, decimal markupPercent, QuoteItemDto item, QuoteConfigDto config, ItemOverrideDto? itemOverride)
    {
        // Get room types, filtering by item override if specified
        var roomTypes = rc.Seasons
            .SelectMany(s => s.Rates)
            .Where(r => r.RoomType != null)
            .Select(r => r.RoomType!)
            .DistinctBy(rt => rt.Id)
            .OrderBy(rt => rt.SortOrder)
            .ToList();
        
        // Filter room types if item has specific selections
        if (itemOverride?.IncludedRoomTypeIds?.Any() == true)
        {
            roomTypes = roomTypes.Where(rt => itemOverride.IncludedRoomTypeIds.Contains(rt.Id)).ToList();
        }

        item.RoomTypes = roomTypes.Select(rt => new QuoteRoomTypeDto
        {
            Id = rt.Id,
            Code = rt.Code,
            Name = rt.Name,
            Description = rt.Description
        }).ToList();

        // Get conversion rate for display (ConvertedPrice before markup/rounding)
        var conversionRate = _pricing.GetConversionRate(contractCurrency, outputCurrency);

        // Get seasons, filtering by travel dates and item override
        var seasons = rc.Seasons.Where(s => !s.IsBlackout).ToList();
        
        // Filter by travel dates if enabled
        if (config.FilterByTravelDates && config.TravelStartDate.HasValue && config.TravelEndDate.HasValue)
        {
            seasons = FilterSeasonsByTravelDates(seasons, config.TravelStartDate.Value, config.TravelEndDate.Value);
        }
        
        // Filter by item-specific season selection
        if (itemOverride?.IncludedSeasonIds?.Any() == true)
        {
            seasons = seasons.Where(s => itemOverride.IncludedSeasonIds.Contains(s.Id)).ToList();
        }

        item.Seasons = seasons.Select(s => new QuoteSeasonDto
        {
            Id = s.Id,
            Name = s.Name,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            IsBlackout = s.IsBlackout,
            Notes = s.Notes,
            Rates = s.Rates
                .Where(r => r.RoomType != null && r.IsIncluded)
                .Where(r => itemOverride?.IncludedRoomTypeIds?.Any() != true || itemOverride.IncludedRoomTypeIds.Contains(r.RoomTypeId))
                .Select(r => new QuoteRateDto
            {
                RoomTypeId = r.RoomTypeId,
                RoomTypeName = r.RoomType?.Name ?? "",
                RoomTypeCode = r.RoomType?.Code ?? "",
                CostPrice = r.WeekdayRate,
                ConvertedPrice = r.WeekdayRate * conversionRate,
                // Use PricingService for full pipeline: convert → markup → round
                SellingPrice = _pricing.ConvertAndMarkup(r.WeekdayRate, contractCurrency, outputCurrency, markupPercent),
                WeekendCostPrice = r.WeekendRate,
                WeekendSellingPrice = r.WeekendRate.HasValue 
                    ? _pricing.ConvertAndMarkup(r.WeekendRate.Value, contractCurrency, outputCurrency, markupPercent)
                    : null,
                IsIncluded = r.IsIncluded
            }).ToList()
        }).ToList();
    }

    private void MapCategoryRates(RateCard rc, string contractCurrency, string outputCurrency, decimal markupPercent, QuoteItemDto item, QuoteConfigDto config, ItemOverrideDto? itemOverride)
    {
        // Get categories, filtering by item override if specified
        var categories = rc.Seasons
            .SelectMany(s => s.Rates)
            .Where(r => r.RateCategory != null)
            .Select(r => r.RateCategory!)
            .DistinctBy(c => c.Id)
            .OrderBy(c => c.SortOrder)
            .ToList();
        
        // Filter categories if item has specific selections
        if (itemOverride?.IncludedCategoryIds?.Any() == true)
        {
            categories = categories.Where(c => itemOverride.IncludedCategoryIds.Contains(c.Id)).ToList();
        }

        // Get seasons, filtering by travel dates and item override
        var seasons = rc.Seasons.Where(s => !s.IsBlackout).ToList();
        
        // Filter by travel dates if enabled
        if (config.FilterByTravelDates && config.TravelStartDate.HasValue && config.TravelEndDate.HasValue)
        {
            seasons = FilterSeasonsByTravelDates(seasons, config.TravelStartDate.Value, config.TravelEndDate.Value);
        }
        
        // Filter by item-specific season selection
        if (itemOverride?.IncludedSeasonIds?.Any() == true)
        {
            seasons = seasons.Where(s => itemOverride.IncludedSeasonIds.Contains(s.Id)).ToList();
        }

        item.Categories = categories.Select(cat => new QuoteCategoryDto
        {
            Id = cat.Id,
            Code = cat.Code,
            Name = cat.Name,
            Description = cat.Description,
            Capacity = cat.Capacity,
            SeasonRates = seasons.Select(s =>
            {
                var rate = s.Rates.FirstOrDefault(r => r.RateCategoryId == cat.Id && r.IsIncluded);
                return new QuoteCategoryRateDto
                {
                    SeasonId = s.Id,
                    SeasonName = s.Name,
                    CostPrice = rate?.WeekdayRate ?? 0,
                    // Use PricingService for full pipeline: convert → markup → round
                    SellingPrice = rate != null 
                        ? _pricing.ConvertAndMarkup(rate.WeekdayRate, contractCurrency, outputCurrency, markupPercent)
                        : 0,
                    IsBlackout = s.IsBlackout
                };
            }).ToList()
        }).ToList();

        item.Seasons = seasons.Select(s => new QuoteSeasonDto
        {
            Id = s.Id,
            Name = s.Name,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            IsBlackout = s.IsBlackout,
            Notes = s.Notes
        }).ToList();
    }
    
    /// <summary>
    /// Filters seasons to only include those that overlap with the travel date range.
    /// </summary>
    private List<RateSeason> FilterSeasonsByTravelDates(
        List<RateSeason> seasons, 
        DateOnly travelStart, 
        DateOnly travelEnd)
    {
        return seasons
            .Where(s => s.StartDate <= travelEnd && s.EndDate >= travelStart)
            .ToList();
    }

    // ===== GROUPING HELPERS =====

    private List<QuoteInventoryGroupDto> GroupByType(
        List<RateCard> rateCards, 
        QuoteConfigDto config, 
        Currency? outputCurrency, 
        Currency? baseCurrency)
    {
        return rateCards
            .GroupBy(rc => rc.InventoryItem?.Type ?? InventoryType.Hotel)
            .Select(g => new QuoteInventoryGroupDto
            {
                Type = g.Key,
                Items = g.Select(rc => MapToQuoteItem(rc, config, outputCurrency, baseCurrency)).ToList()
            })
            .OrderBy(g => g.Type)
            .ToList();
    }

    private List<QuoteInventoryGroupDto> GroupByDestination(
        List<RateCard> rateCards, 
        QuoteConfigDto config, 
        Currency? outputCurrency, 
        Currency? baseCurrency)
    {
        // Group by destination, but still use InventoryType for the group header
        // This creates a "virtual" grouping where destination is the primary sort
        var byDestination = rateCards
            .GroupBy(rc => rc.InventoryItem?.Destination?.Name ?? "Other")
            .SelectMany((g, groupIndex) => g.Select(rc => new 
            { 
                RateCard = rc, 
                Destination = g.Key,
                DestinationOrder = groupIndex
            }))
            .OrderBy(x => x.DestinationOrder)
            .ThenBy(x => x.RateCard.InventoryItem?.Type)
            .ToList();

        // Create groups by destination with a custom type label
        return byDestination
            .GroupBy(x => x.Destination)
            .Select(g => new QuoteInventoryGroupDto
            {
                Type = InventoryType.Hotel, // Fallback type
                GroupTitle = $"🌍 {g.Key}", // Custom title with destination
                Items = g.Select(x => MapToQuoteItem(x.RateCard, config, outputCurrency, baseCurrency)).ToList()
            })
            .ToList();
    }

    private List<QuoteInventoryGroupDto> NoGrouping(
        List<RateCard> rateCards, 
        QuoteConfigDto config, 
        Currency? outputCurrency, 
        Currency? baseCurrency)
    {
        // Preserve user's sort order - maintain the order from config.RateCardIds
        var orderedRateCards = config.RateCardIds
            .Select(id => rateCards.FirstOrDefault(rc => rc.Id == id))
            .Where(rc => rc != null)
            .Select(rc => rc!)
            .ToList();

        // Single group with all items in user order
        return new List<QuoteInventoryGroupDto>
        {
            new QuoteInventoryGroupDto
            {
                Type = InventoryType.Hotel, // Doesn't matter for "none"
                GroupTitle = "✨ Your Selection",
                Items = orderedRateCards.Select(rc => MapToQuoteItem(rc, config, outputCurrency, baseCurrency)).ToList()
            }
        };
    }
}
