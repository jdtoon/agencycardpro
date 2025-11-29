using Swap.Htmx.State;

namespace AgencyCardPro.Modules.Quotes.Services;

/// <summary>
/// SwapState for the Quote Builder form. Handles all configuration state
/// with proper model binding for hidden fields.
/// </summary>
public class QuoteBuilderState : SwapState
{
    // Rate Card Selection (comma-separated IDs)
    public string RateCardIds { get; set; } = "";
    
    // Client Info
    public string? ClientName { get; set; }
    public string? ClientEmail { get; set; }
    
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
            ClientName = ClientName,
            ClientEmail = ClientEmail,
            OutputCurrency = OutputCurrency,
            MarkupPercentage = MarkupPercentage,
            TemplateLayout = TemplateLayout,
            ShowImages = ShowImages,
            ShowMealPlan = ShowMealPlan,
            ShowFooter = ShowFooter,
            ShowRoomDescriptions = ShowRoomDescriptions,
            Notes = Notes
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
            ClientName = config.ClientName,
            ClientEmail = config.ClientEmail,
            OutputCurrency = config.OutputCurrency,
            MarkupPercentage = config.MarkupPercentage,
            TemplateLayout = config.TemplateLayout,
            ShowImages = config.ShowImages,
            ShowMealPlan = config.ShowMealPlan,
            ShowFooter = config.ShowFooter,
            ShowRoomDescriptions = config.ShowRoomDescriptions,
            Notes = config.Notes
        };
    }
}
