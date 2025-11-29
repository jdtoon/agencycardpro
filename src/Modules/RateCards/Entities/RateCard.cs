using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Settings.Entities;

namespace AgencyCardPro.Modules.RateCards.Entities;

public enum RateCardStatus
{
    Draft,
    Active,
    Archived
}

public class RateCard : IAuditableEntity
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public RateCardStatus Status { get; set; } = RateCardStatus.Draft;
    
    // Relationships
    public int InventoryItemId { get; set; }
    public int? DefaultMealPlanId { get; set; }
    
    // Contract Details
    public required string ContractCurrency { get; set; }  // Currency code e.g., "SAR"
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    
    // Metadata
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }  // Contract remarks, terms, etc.
    
    // Audit
    public string? CreatedByUserId { get; set; }
    public string? ModifiedByUserId { get; set; }
    
    // Navigation properties
    public InventoryItem? InventoryItem { get; set; }
    public MealPlan? DefaultMealPlan { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
    public ICollection<RateSeason> Seasons { get; set; } = new List<RateSeason>();
}

public class RateSeason
{
    public int Id { get; set; }
    public int RateCardId { get; set; }
    public required string Name { get; set; }  // e.g., "Early Summer", "Peak Season"
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int SortOrder { get; set; }
    public bool IsBlackout { get; set; }  // True = Stop Sell / Sold Out
    public string? Notes { get; set; }  // Season-specific remarks
    
    // Navigation properties
    public RateCard? RateCard { get; set; }
    public ICollection<RoomRate> Rates { get; set; } = new List<RoomRate>();
}

public class RoomRate
{
    public int Id { get; set; }
    public int RateSeasonId { get; set; }
    public int RoomTypeId { get; set; }           // FK to RoomType (Hotels)
    public int? RateCategoryId { get; set; }      // FK to RateCategory (non-Hotels: Flights, Transfers, etc.)
    public int? MealPlanId { get; set; }          // Override meal plan (optional)
    
    // Pricing
    public decimal WeekdayRate { get; set; }
    public decimal? WeekendRate { get; set; }     // Null = same as weekday
    public bool IsIncluded { get; set; } = true;  // False = don't show in quotes
    
    // Navigation properties
    public RateSeason? Season { get; set; }
    public RoomType? RoomType { get; set; }
    public RateCategory? RateCategory { get; set; }
    public MealPlan? MealPlan { get; set; }
}
