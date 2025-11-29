using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;

namespace AgencyCardPro.Modules.Inventory.Entities;

public enum InventoryType
{
    Hotel,
    Flight,
    Excursion,
    Transfer,
    Visa,
    Other
}

public class InventoryItem
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public InventoryType Type { get; set; }
    public string? Description { get; set; }
    public decimal BaseCost { get; set; }
    public string? ImageUrl { get; set; }
    public string? Address { get; set; }
    public int? Rating { get; set; }  // 1-5 stars for hotels
    
    // Foreign keys to master data
    public int? DestinationId { get; set; }
    public int? SupplierId { get; set; }
    
    // Legacy field - kept for backward compatibility, prefer SupplierId
    public string? Supplier { get; set; }
    
    // Navigation properties
    public Destination? Destination { get; set; }
    public Supplier? SupplierEntity { get; set; }
    public ICollection<RateCard> RateCards { get; set; } = new List<RateCard>();
}
