using AgencyCardPro.Modules.RateCards.Entities;

namespace AgencyCardPro.Modules.Settings.Entities;

public class RoomType
{
    public int Id { get; set; }
    public required string Code { get; set; }      // e.g., "STD", "DLX", "STE", "VIL"
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<RoomRate> RoomRates { get; set; } = new List<RoomRate>();
}
