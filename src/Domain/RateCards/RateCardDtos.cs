using AgencyCardPro.Data.Entities;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Domain.RateCards;

/// <summary>
/// DTO for rate card list display.
/// </summary>
public class RateCardListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public RateCardStatus Status { get; set; }
    public string InventoryName { get; set; } = "";
    public InventoryType InventoryType { get; set; }
    public string? MealPlanName { get; set; }
    public string ContractCurrency { get; set; } = "";
    public int SeasonCount { get; set; }
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public DateTime UpdatedAt { get; set; }
    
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
/// Filter parameters for rate card list.
/// </summary>
public class RateCardFilterDto
{
    public string? Type { get; set; }
    public int? ItemId { get; set; }
    public RateCardStatus? Status { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}
