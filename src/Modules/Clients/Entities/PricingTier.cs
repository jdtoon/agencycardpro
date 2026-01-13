using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth.Entities;

namespace AgencyCardPro.Modules.Clients.Entities;

/// <summary>
/// Pricing tier entity for defining default markup rates for groups of clients.
/// Examples: "Standard Agent 15%", "VIP Partner 10%", "Direct Consumer 25%"
/// </summary>
public class PricingTier : IAuditableEntity
{
    public int Id { get; set; }
    
    /// <summary>Tier name (e.g., "Standard Agent", "VIP Partner")</summary>
    public required string Name { get; set; }
    
    /// <summary>Optional description explaining the tier</summary>
    public string? Description { get; set; }
    
    /// <summary>Default markup percentage to apply to quotes (e.g., 15.00 for 15%)</summary>
    public decimal DefaultMarkupPercentage { get; set; } = 10m;
    
    /// <summary>Whether this tier is currently active</summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>Display order in selection lists</summary>
    public int SortOrder { get; set; } = 0;
    
    // === Audit Properties (IAuditableEntity) ===
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedByUserId { get; set; }
    public string? ModifiedByUserId { get; set; }
    
    // === Navigation Properties ===
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
    
    /// <summary>Clients assigned to this pricing tier</summary>
    public ICollection<Client> Clients { get; set; } = new List<Client>();
}
