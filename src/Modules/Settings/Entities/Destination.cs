using AgencyCardPro.Data.Entities;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.Settings.Entities;

public class Destination
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? CountryCode { get; set; }  // ISO 2-letter country code
    public string? CountryName { get; set; }  // Cached country name for display
    public string? Region { get; set; }       // Africa, Europe, Asia, etc.
    public string? CoverImageUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
}
