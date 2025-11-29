using AgencyCardPro.Modules.RateCards.Entities;

namespace AgencyCardPro.Modules.Settings.Entities;

public class MealPlan
{
    public int Id { get; set; }
    public required string Code { get; set; }      // e.g., "RO", "BB", "HB", "FB", "AI"
    public required string Name { get; set; }      // e.g., "Room Only", "Bed & Breakfast"
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<RateCard> RateCards { get; set; } = new List<RateCard>();
    public ICollection<RoomRate> RoomRates { get; set; } = new List<RoomRate>();
}
