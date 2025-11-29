using AgencyCardPro.Data.Entities;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.Settings.Entities;

public class Supplier
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? ContactName { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
}
