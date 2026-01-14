using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.RateCards.Entities;

namespace AgencyCardPro.Modules.Quotes.Services;

/// <summary>
/// DTO for filtering quotes in the list view.
/// </summary>
public class QuoteFilterDto
{
    public string? Status { get; set; }
    public string? Search { get; set; }
    public int PageSize { get; set; } = 10;
}

/// <summary>
/// DTO for paginated quote list.
/// </summary>
public class QuotePaginationDto
{
    public List<QuoteListItemDto> Items { get; set; } = new();
    public int PageIndex { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
}

/// <summary>
/// DTO for quote list display.
/// </summary>
public class QuoteListItemDto
{
    public int Id { get; set; }
    public string ReferenceNumber { get; set; } = "";
    public string? ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public QuoteStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int RateCardCount { get; set; }
    public string? FirstRateCardName { get; set; }
    public string OutputCurrency { get; set; } = "";
    
    public string StatusBadgeClass => Status switch
    {
        QuoteStatus.Draft => "badge-warning",
        QuoteStatus.Sent => "badge-primary",
        QuoteStatus.Accepted => "badge-success",
        QuoteStatus.Expired => "badge-secondary",
        _ => "badge-secondary"
    };
}

/// <summary>
/// DTO for quote detail page (Phase 1: Quote -> Booking conversion).
/// </summary>
public class QuoteDetailsDto
{
    public int Id { get; set; }
    public string ReferenceNumber { get; set; } = "";
    public QuoteStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public int? ClientId { get; set; }
    public string ClientName { get; set; } = "";
    public string? ClientEmail { get; set; }
    public string? ClientPhone { get; set; }

    public int RateCardCount { get; set; }
    public DateOnly? TravelStartDate { get; set; }
    public DateOnly? TravelEndDate { get; set; }
}

/// <summary>
/// DTO for quote configuration state - sent from client to server on each preview update.
/// </summary>
public class QuoteConfigDto
{
    // Rate Card Selection (order matters!)
    public List<int> RateCardIds { get; set; } = new();
    
    // Grouping & Ordering
    public string GroupBy { get; set; } = "type";  // "type", "destination", "none"
    
    // Client Info (Sprint 10)
    public int? ClientId { get; set; }
    public string? ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public string? ClientPhone { get; set; }
    
    // Group Handling (Phase 4)
    public bool IsGroup { get; set; } = false;
    public int? Adults { get; set; }
    public int? Children { get; set; }
    public int? Infants { get; set; }
    public int? FocPax { get; set; }
    public string? FocBasis { get; set; }
    
    // Quote Validity
    public DateOnly? ValidUntil { get; set; }
    
    // Travel Date Filtering (Sprint 3)
    public DateOnly? TravelStartDate { get; set; }
    public DateOnly? TravelEndDate { get; set; }
    public bool FilterByTravelDates { get; set; } = false;
    
    // Per-Item Customization (Sprint 4)
    public string? ItemOverrides { get; set; } = "{}";
    
    // Pricing
    public string OutputCurrency { get; set; } = "USD";
    public decimal MarkupPercentage { get; set; } = 10m;
    
    // Display Options
    public string TemplateLayout { get; set; } = "grid";
    public bool ShowImages { get; set; } = true;
    public bool ShowMealPlan { get; set; } = true;
    public bool ShowFooter { get; set; } = true;
    public bool ShowRoomDescriptions { get; set; } = false;
    
    // Notes
    public string? Notes { get; set; }
    public string? InternalNotes { get; set; }  // Not shown on PDF
    
    /// <summary>
    /// Gets per-item overrides as a dictionary.
    /// </summary>
    public Dictionary<int, ItemOverrideDto> GetItemOverrides()
    {
        if (string.IsNullOrWhiteSpace(ItemOverrides) || ItemOverrides == "{}")
            return new Dictionary<int, ItemOverrideDto>();
        
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, ItemOverrideDto>>(ItemOverrides) 
                   ?? new Dictionary<int, ItemOverrideDto>();
        }
        catch
        {
            return new Dictionary<int, ItemOverrideDto>();
        }
    }
}

/// <summary>
/// Per-item override settings for individual rate cards in a quote.
/// </summary>
public class ItemOverrideDto
{
    // Pricing override (null = use quote default)
    public decimal? Markup { get; set; }
    
    // Display overrides (null = use quote default)
    public bool? ShowImage { get; set; }
    public bool? ShowMealPlan { get; set; }
    
    // Custom content
    public string? Notes { get; set; }  // Appears below item on PDF
    public string? DisplayName { get; set; }  // Override inventory name
    
    // Season/Room filtering (null = include all)
    public List<int>? IncludedSeasonIds { get; set; }
    public List<int>? IncludedRoomTypeIds { get; set; }
    public List<int>? IncludedCategoryIds { get; set; }  // For non-hotel items
    
    /// <summary>
    /// Returns true if this override has any meaningful values set.
    /// </summary>
    public bool HasAnyOverride => 
        Markup.HasValue || 
        ShowImage.HasValue || 
        ShowMealPlan.HasValue || 
        !string.IsNullOrWhiteSpace(Notes) ||
        !string.IsNullOrWhiteSpace(DisplayName) ||
        IncludedSeasonIds?.Any() == true ||
        IncludedRoomTypeIds?.Any() == true ||
        IncludedCategoryIds?.Any() == true;
}

/// <summary>
/// DTO for rate card display in the selector.
/// </summary>
public class RateCardSelectorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public RateCardStatus Status { get; set; }
    
    // Inventory Info
    public string InventoryName { get; set; } = "";
    public InventoryType InventoryType { get; set; }
    public string? DestinationName { get; set; }
    public int? Rating { get; set; }
    
    // Rate Card Details
    public string ContractCurrency { get; set; } = "";
    public int SeasonCount { get; set; }
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public string? MealPlanName { get; set; }
    
    public string TypeIcon => InventoryType switch
    {
        InventoryType.Hotel => "🏨",
        InventoryType.Flight => "✈️",
        InventoryType.Excursion => "🎯",
        InventoryType.Transfer => "🚐",
        InventoryType.Visa => "📄",
        _ => "📦"
    };
    
    public string StatusBadgeClass => Status switch
    {
        RateCardStatus.Active => "badge-success",
        RateCardStatus.Draft => "badge-warning",
        RateCardStatus.Archived => "badge-secondary",
        _ => "badge-secondary"
    };
}

/// <summary>
/// View model for the selected rate cards panel.
/// </summary>
public class SelectedRateCardsViewModel
{
    public List<SelectedRateCardItemDto> Items { get; set; } = new();
    public string GroupBy { get; set; } = "type";
}

/// <summary>
/// Simplified DTO for displaying a selected rate card in the panel.
/// </summary>
public class SelectedRateCardItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public InventoryType Type { get; set; }
    public string? Destination { get; set; }
    public string ContractCurrency { get; set; } = "";
    public int SortOrder { get; set; }
    public bool HasOverride { get; set; } = false;  // Indicates item has custom settings
    
    public string TypeIcon => Type switch
    {
        InventoryType.Hotel => "🏨",
        InventoryType.Flight => "✈️",
        InventoryType.Excursion => "🎯",
        InventoryType.Transfer => "🚐",
        InventoryType.Visa => "📄",
        _ => "📦"
    };
}

/// <summary>
/// View model for rendering PDF templates and live preview.
/// Contains all data needed to render a complete quote.
/// </summary>
public class QuotePdfViewModel
{
    // Quote Info
    public string ReferenceNumber { get; set; } = "";
    public string ClientName { get; set; } = "Valued Client";
    public string? ClientEmail { get; set; }
    public string? ClientPhone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
    public DateOnly? ValidUntil { get; set; }
    
    // Group Handling (Phase 4)
    public bool IsGroup { get; set; } = false;
    public int? Adults { get; set; }
    public int? Children { get; set; }
    public int? Infants { get; set; }
    public int? FocPax { get; set; }
    public string? FocBasis { get; set; }
    public int TotalPax => (Adults ?? 0) + (Children ?? 0) + (Infants ?? 0);
    public int PayingPax => Math.Max(0, TotalPax - (FocPax ?? 0));
    
    // Display Options
    public string TemplateLayout { get; set; } = "grid";
    public bool ShowImages { get; set; } = true;
    public bool ShowMealPlan { get; set; } = true;
    public bool ShowFooter { get; set; } = true;
    public bool ShowRoomDescriptions { get; set; } = false;
    
    // Agency Branding (placeholder for future)
    public string AgencyName { get; set; } = "Travel Agency";
    public string? AgencyLogoUrl { get; set; }
    public string? AgencyAddress { get; set; } = "123 Travel Street";
    public string? AgencyPhone { get; set; }
    public string? AgencyEmail { get; set; }
    public string? AgencyWebsite { get; set; }
    public string? AgencyFooterText { get; set; } = "Terms & Conditions Apply. Rates are subject to availability.";
    public string PrimaryColor { get; set; } = "#10B981";
    
    // Currency
    public string CurrencyCode { get; set; } = "USD";
    public string CurrencySymbol { get; set; } = "$";
    public decimal MarkupPercentage { get; set; }
    
    // Rate Data (hotels, flights, etc. - all grouped)
    public List<QuoteInventoryGroupDto> InventoryGroups { get; set; } = new();
    
    // Helpers
    public string FormatPrice(decimal amount) 
        => $"{CurrencySymbol}{amount:N0}";
        
    public string FormatPriceDecimal(decimal amount) 
        => $"{CurrencySymbol}{amount:N2}";
        
    public bool HasContent => InventoryGroups.Any();
}

/// <summary>
/// Groups rate cards by inventory type (Hotels, Flights, etc.)
/// </summary>
public class QuoteInventoryGroupDto
{
    public InventoryType Type { get; set; }
    public string? GroupTitle { get; set; }  // Custom title (overrides TypeName when set)
    
    public string TypeName => GroupTitle ?? Type.ToString();
    public string TypeIcon => GroupTitle != null ? "" : Type switch
    {
        InventoryType.Hotel => "🏨",
        InventoryType.Flight => "✈️",
        InventoryType.Excursion => "🎯",
        InventoryType.Transfer => "🚐",
        InventoryType.Visa => "📄",
        _ => "📦"
    };
    
    public List<QuoteItemDto> Items { get; set; } = new();
}

/// <summary>
/// Represents a single inventory item with its rate data for the quote.
/// </summary>
public class QuoteItemDto
{
    public int RateCardId { get; set; }
    public string Name { get; set; } = "";
    public string? Destination { get; set; }
    public string? ImageUrl { get; set; }
    public int? Rating { get; set; }
    public string? MealPlan { get; set; }
    public string? MealPlanCode { get; set; }
    public InventoryType Type { get; set; }
    public string ContractCurrency { get; set; } = "";
    public string? Notes { get; set; }
    
    // Per-item customization (Sprint 4)
    public string? ItemNotes { get; set; }  // Custom notes for this item on PDF
    public decimal? CustomMarkup { get; set; }  // Per-item markup (null = use quote default)
    public bool HasOverride { get; set; } = false;  // Indicates this item has custom settings
    
    // For Hotels: Room types as columns, Seasons as rows
    public List<QuoteRoomTypeDto> RoomTypes { get; set; } = new();
    public List<QuoteSeasonDto> Seasons { get; set; } = new();
    
    // For Non-Hotels: Categories as rows, Seasons as columns
    public List<QuoteCategoryDto> Categories { get; set; } = new();
    
    // Stars display helper
    public string StarsDisplay => Rating.HasValue 
        ? new string('★', Rating.Value) + new string('☆', 5 - Rating.Value)
        : "";
}

/// <summary>
/// Room type column header for hotel rate grids.
/// </summary>
public class QuoteRoomTypeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
}

/// <summary>
/// Rate category (for non-hotels) with its rate per season.
/// </summary>
public class QuoteCategoryDto
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public int? Capacity { get; set; }
    
    // Rates per season
    public List<QuoteCategoryRateDto> SeasonRates { get; set; } = new();
}

/// <summary>
/// A rate for a category in a specific season.
/// </summary>
public class QuoteCategoryRateDto
{
    public int SeasonId { get; set; }
    public string SeasonName { get; set; } = "";
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public bool IsBlackout { get; set; }
}

/// <summary>
/// Season row with rates per room type (for hotels).
/// </summary>
public class QuoteSeasonDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsBlackout { get; set; }
    public string? Notes { get; set; }
    
    // Formatted date range
    public string DateRange => $"{StartDate:dd MMM} - {EndDate:dd MMM yyyy}";
    
    // Rates per room type (for hotels)
    public List<QuoteRateDto> Rates { get; set; } = new();
}

/// <summary>
/// Individual rate cell data.
/// </summary>
public class QuoteRateDto
{
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = "";
    public string RoomTypeCode { get; set; } = "";
    
    public decimal CostPrice { get; set; }       // Original price in contract currency
    public decimal ConvertedPrice { get; set; }  // Price in output currency (before markup)
    public decimal SellingPrice { get; set; }    // Final price (converted + markup)
    
    public decimal? WeekendCostPrice { get; set; }
    public decimal? WeekendSellingPrice { get; set; }
    
    public bool IsIncluded { get; set; } = true;
}
