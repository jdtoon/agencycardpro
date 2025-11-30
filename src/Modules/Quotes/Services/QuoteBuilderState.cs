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
    
    // Client Info
    public string? ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public string? ClientPhone { get; set; }
    
    // Quote Validity
    public DateOnly? ValidUntil { get; set; }
    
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
            ClientName = ClientName,
            ClientEmail = ClientEmail,
            ClientPhone = ClientPhone,
            ValidUntil = ValidUntil,
            OutputCurrency = OutputCurrency,
            MarkupPercentage = MarkupPercentage,
            TemplateLayout = TemplateLayout,
            ShowImages = ShowImages,
            ShowMealPlan = ShowMealPlan,
            ShowFooter = ShowFooter,
            ShowRoomDescriptions = ShowRoomDescriptions,
            Notes = Notes,
            InternalNotes = InternalNotes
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
            ClientName = config.ClientName,
            ClientEmail = config.ClientEmail,
            ClientPhone = config.ClientPhone,
            ValidUntil = config.ValidUntil,
            OutputCurrency = config.OutputCurrency,
            MarkupPercentage = config.MarkupPercentage,
            TemplateLayout = config.TemplateLayout,
            ShowImages = config.ShowImages,
            ShowMealPlan = config.ShowMealPlan,
            ShowFooter = config.ShowFooter,
            ShowRoomDescriptions = config.ShowRoomDescriptions,
            Notes = config.Notes,
            InternalNotes = config.InternalNotes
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
}
