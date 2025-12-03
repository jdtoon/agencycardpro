using AgencyCardPro.Modules.Auth.Entities;

namespace AgencyCardPro.Modules.Quotes.Entities;

/// <summary>
/// Stores a snapshot of quote configuration at a point in time.
/// Each save creates a new version, enabling history tracking and restore.
/// </summary>
public class QuoteVersion
{
    public int Id { get; set; }
    
    /// <summary>Reference to the parent quote</summary>
    public int QuoteId { get; set; }
    
    /// <summary>Sequential version number (1, 2, 3...)</summary>
    public int VersionNumber { get; set; }
    
    /// <summary>Optional notes describing what changed in this version</summary>
    public string? VersionNotes { get; set; }
    
    /// <summary>
    /// JSON snapshot of QuoteConfigDto at time of save.
    /// Contains: RateCardIds, GroupBy, Client info, Pricing, Display options, Notes, ItemOverrides.
    /// </summary>
    public string ConfigSnapshot { get; set; } = "{}";
    
    /// <summary>Timestamp when this version was created</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>User who created this version</summary>
    public string? CreatedByUserId { get; set; }
    
    // === Navigation Properties ===
    public Quote? Quote { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
}
