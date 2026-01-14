using System.Text.Json;
using Swap.Htmx.State;

namespace AgencyCardPro.Modules.Quotes.Services;

/// <summary>
/// SwapState for the Quote Builder form. Handles all configuration state
/// with proper model binding for hidden fields.
/// </summary>
public class QuoteBuilderState : SwapState
{
    // Rate Card Selection (comma-separated IDs - ORDER MATTERS!)
    public string RateCardIds { get; set; } = "";
    
    // Grouping & Ordering
    public string GroupBy { get; set; } = "type";  // "type", "destination", "none"
    
    // Client Link
    public int? ClientId { get; set; }
    
    // Client Info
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
    // JSON format: {"rateCardId": {"markup": 15, "notes": "VIP", ...}}
    public string ItemOverrides { get; set; } = "{}";
    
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
    public string? InternalNotes { get; set; }
    
    /// <summary>
    /// Converts the comma-separated RateCardIds to a List of integers.
    /// </summary>
    public List<int> GetRateCardIdList()
    {
        if (string.IsNullOrWhiteSpace(RateCardIds))
            return new List<int>();
            
        return RateCardIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Where(s => int.TryParse(s, out _))
            .Select(int.Parse)
            .ToList();
    }
    
    /// <summary>
    /// Creates a QuoteConfigDto from this state for service calls.
    /// </summary>
    public QuoteConfigDto ToConfigDto()
    {
        return new QuoteConfigDto
        {
            RateCardIds = GetRateCardIdList(),
            GroupBy = GroupBy,
            ClientId = ClientId,
            ClientName = ClientName,
            ClientEmail = ClientEmail,
            ClientPhone = ClientPhone,
            IsGroup = IsGroup,
            Adults = Adults,
            Children = Children,
            Infants = Infants,
            FocPax = FocPax,
            FocBasis = FocBasis,
            ValidUntil = ValidUntil,
            OutputCurrency = OutputCurrency,
            MarkupPercentage = MarkupPercentage,
            TemplateLayout = TemplateLayout,
            ShowImages = ShowImages,
            ShowMealPlan = ShowMealPlan,
            ShowFooter = ShowFooter,
            ShowRoomDescriptions = ShowRoomDescriptions,
            Notes = Notes,
            InternalNotes = InternalNotes,
            TravelStartDate = TravelStartDate,
            TravelEndDate = TravelEndDate,
            FilterByTravelDates = FilterByTravelDates,
            ItemOverrides = ItemOverrides
        };
    }
    
    /// <summary>
    /// Creates state from an existing QuoteConfigDto.
    /// </summary>
    public static QuoteBuilderState FromConfigDto(QuoteConfigDto config)
    {
        return new QuoteBuilderState
        {
            RateCardIds = string.Join(",", config.RateCardIds),
            GroupBy = config.GroupBy,
            ClientId = config.ClientId,
            ClientName = config.ClientName,
            ClientEmail = config.ClientEmail,
            ClientPhone = config.ClientPhone,
            IsGroup = config.IsGroup,
            Adults = config.Adults,
            Children = config.Children,
            Infants = config.Infants,
            FocPax = config.FocPax,
            FocBasis = config.FocBasis,
            ValidUntil = config.ValidUntil,
            OutputCurrency = config.OutputCurrency,
            MarkupPercentage = config.MarkupPercentage,
            TemplateLayout = config.TemplateLayout,
            ShowImages = config.ShowImages,
            ShowMealPlan = config.ShowMealPlan,
            ShowFooter = config.ShowFooter,
            ShowRoomDescriptions = config.ShowRoomDescriptions,
            Notes = config.Notes,
            InternalNotes = config.InternalNotes,
            TravelStartDate = config.TravelStartDate,
            TravelEndDate = config.TravelEndDate,
            FilterByTravelDates = config.FilterByTravelDates,
            ItemOverrides = config.ItemOverrides ?? "{}"
        };
    }
    
    /// <summary>
    /// Adds a rate card ID to the selection (maintains order).
    /// </summary>
    public void AddRateCardId(int id)
    {
        var ids = GetRateCardIdList();
        if (!ids.Contains(id))
        {
            ids.Add(id);
            RateCardIds = string.Join(",", ids);
        }
    }
    
    /// <summary>
    /// Removes a rate card ID from the selection.
    /// </summary>
    public void RemoveRateCardId(int id)
    {
        var ids = GetRateCardIdList();
        ids.Remove(id);
        RateCardIds = string.Join(",", ids);
    }
    
    /// <summary>
    /// Gets per-item overrides as a dictionary.
    /// </summary>
    public Dictionary<int, ItemOverrideDto> GetItemOverrides()
    {
        if (string.IsNullOrWhiteSpace(ItemOverrides) || ItemOverrides == "{}")
            return new Dictionary<int, ItemOverrideDto>();
        
        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, ItemOverrideDto>>(ItemOverrides) 
                   ?? new Dictionary<int, ItemOverrideDto>();
        }
        catch
        {
            return new Dictionary<int, ItemOverrideDto>();
        }
    }
    
    /// <summary>
    /// Sets per-item overrides from a dictionary.
    /// </summary>
    public void SetItemOverrides(Dictionary<int, ItemOverrideDto> overrides)
    {
        ItemOverrides = JsonSerializer.Serialize(overrides);
    }
    
    /// <summary>
    /// Gets the override for a specific rate card, or null if none exists.
    /// </summary>
    public ItemOverrideDto? GetItemOverride(int rateCardId)
    {
        var overrides = GetItemOverrides();
        return overrides.TryGetValue(rateCardId, out var dto) ? dto : null;
    }
    
    /// <summary>
    /// Sets or updates an override for a specific rate card.
    /// </summary>
    public void SetItemOverride(int rateCardId, ItemOverrideDto dto)
    {
        var overrides = GetItemOverrides();
        overrides[rateCardId] = dto;
        SetItemOverrides(overrides);
    }
    
    /// <summary>
    /// Removes the override for a specific rate card.
    /// </summary>
    public void RemoveItemOverride(int rateCardId)
    {
        var overrides = GetItemOverrides();
        overrides.Remove(rateCardId);
        SetItemOverrides(overrides);
    }
}
