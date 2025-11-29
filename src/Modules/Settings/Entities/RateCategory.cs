using AgencyCardPro.Data.Entities;
using InventoryType = AgencyCardPro.Modules.Inventory.Entities.InventoryType;

namespace AgencyCardPro.Modules.Settings.Entities;

/// <summary>
/// Unified rate category entity for non-hotel inventory types.
/// Similar to how RoomType works for Hotels, this provides classification for:
/// - Flights: Fare Classes (Economy, Business, First)
/// - Excursions: Ticket Types (Adult, Child, Infant)
/// - Transfers: Vehicle Types (Sedan, Van, Coach)
/// - Visas: Processing Types (Standard, Express, Emergency)
/// </summary>
public class RateCategory
{
    public int Id { get; set; }
    
    /// <summary>
    /// Which inventory type this category applies to (Flight, Excursion, Transfer, Visa).
    /// Hotels use RoomType instead.
    /// </summary>
    public InventoryType ForType { get; set; }
    
    /// <summary>
    /// Short code for display in grids (e.g., "ECO", "BUS", "ADT", "SDN")
    /// </summary>
    public required string Code { get; set; }
    
    /// <summary>
    /// Full name (e.g., "Economy Class", "Adult", "Sedan")
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Optional description or notes
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Capacity - primarily for vehicles (e.g., Sedan = 3, Van = 12)
    /// </summary>
    public int? Capacity { get; set; }
    
    /// <summary>
    /// Display order within the same ForType
    /// </summary>
    public int SortOrder { get; set; }
    
    /// <summary>
    /// Whether this category is available for selection
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<RoomRate> RoomRates { get; set; } = new List<RoomRate>();
}
