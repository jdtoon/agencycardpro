using AgencyCardPro.Data;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using AgencyCardPro.Modules.Settings.Services;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Quotes.Services;

/// <summary>
/// Service for building quote view models for PDF generation and live preview.
/// Handles rate card data loading, currency conversion, markup calculation, and grouping.
/// </summary>
public interface IQuoteViewModelBuilder
{
    /// <summary>
    /// Builds a complete view model for rendering quote PDFs and previews.
    /// </summary>
    Task<QuotePdfViewModel> BuildAsync(QuoteConfigDto config);
}

/// <summary>
/// Implementation of quote view model builder.
/// Extracted from QuoteService for better separation of concerns.
/// </summary>
public class QuoteViewModelBuilder : IQuoteViewModelBuilder
{
    private readonly AppDbContext _db;
    private readonly IPricingService _pricing;

    public QuoteViewModelBuilder(AppDbContext db, IPricingService pricing)
    {
        _db = db;
        _pricing = pricing;
    }

    public async Task<QuotePdfViewModel> BuildAsync(QuoteConfigDto config)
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
        var inventoryGroups = config.GroupBy switch
        {
            "destination" => GroupByDestination(rateCards, config, outputCurrency, baseCurrency),
            "none" => NoGrouping(rateCards, config, outputCurrency, baseCurrency),
            _ => GroupByType(rateCards, config, outputCurrency, baseCurrency) // default: "type"
        };

        return new QuotePdfViewModel
        {
            ReferenceNumber = "PREVIEW", // Preview only, actual reference assigned on save
            ClientName = config.ClientName ?? "Valued Client",
            ClientEmail = config.ClientEmail,
            ClientPhone = config.ClientPhone,
            ValidUntil = config.ValidUntil,
            CreatedAt = DateTime.UtcNow,
            Notes = config.Notes,
            IsGroup = config.IsGroup,
            Adults = config.Adults,
            Children = config.Children,
            Infants = config.Infants,
            FocPax = config.FocPax,
            FocBasis = config.FocBasis,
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

    #region Item Mapping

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

    private void MapHotelRates(
        RateCard rc, 
        string contractCurrency, 
        string outputCurrency, 
        decimal markupPercent, 
        QuoteItemDto item, 
        QuoteConfigDto config, 
        ItemOverrideDto? itemOverride)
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

    private void MapCategoryRates(
        RateCard rc, 
        string contractCurrency, 
        string outputCurrency, 
        decimal markupPercent, 
        QuoteItemDto item, 
        QuoteConfigDto config, 
        ItemOverrideDto? itemOverride)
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

    #endregion

    #region Filtering

    /// <summary>
    /// Filters seasons to only include those that overlap with the travel date range.
    /// </summary>
    private static List<RateSeason> FilterSeasonsByTravelDates(
        List<RateSeason> seasons, 
        DateOnly travelStart, 
        DateOnly travelEnd)
    {
        return seasons
            .Where(s => s.StartDate <= travelEnd && s.EndDate >= travelStart)
            .ToList();
    }

    #endregion

    #region Grouping Strategies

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

    #endregion
}
