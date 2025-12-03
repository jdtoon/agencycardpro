using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.RateCards.Entities;

/// <summary>
/// Pre-defined templates for creating rate cards with season structures.
/// System templates are seeded; users can create custom templates from existing rate cards.
/// </summary>
public class RateCardTemplate
{
    public int Id { get; set; }
    
    /// <summary>
    /// Template name (e.g., "4-Season Standard", "Year-Round Fixed")
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Which inventory type this template is for
    /// </summary>
    public InventoryType ForType { get; set; }
    
    /// <summary>
    /// Brief description of when to use this template
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// JSON array of season definitions:
    /// [{ "name": "Peak Season", "monthStart": 12, "dayStart": 15, "monthEnd": 1, "dayEnd": 15 }, ...]
    /// For non-date-based (like flights), uses relative structure:
    /// [{ "name": "Economy", "sortOrder": 1 }, { "name": "Business", "sortOrder": 2 }]
    /// </summary>
    public string SeasonsJson { get; set; } = "[]";
    
    /// <summary>
    /// True for built-in system templates, false for user-created
    /// </summary>
    public bool IsSystem { get; set; }
    
    /// <summary>
    /// When this template was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Season definition within a template (deserialized from SeasonsJson)
/// </summary>
public class TemplateSeasonDefinition
{
    public string Name { get; set; } = string.Empty;
    
    // For date-based seasons (hotels)
    public int? MonthStart { get; set; }
    public int? DayStart { get; set; }
    public int? MonthEnd { get; set; }
    public int? DayEnd { get; set; }
    
    // For all types
    public int SortOrder { get; set; }
    public bool IsBlackout { get; set; }
    public string? Notes { get; set; }
}
