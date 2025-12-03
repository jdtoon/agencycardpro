using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth.Entities;

namespace AgencyCardPro.Modules.QuoteTemplates.Entities;

/// <summary>
/// Custom PDF template for quote generation.
/// Stores a block-based template definition as JSON that can be rendered to HTML.
/// </summary>
public class QuotePdfTemplate : IAuditableEntity
{
    public int Id { get; set; }
    
    /// <summary>Template name displayed in selector</summary>
    public required string Name { get; set; }
    
    /// <summary>Brief description of template style</summary>
    public string? Description { get; set; }
    
    /// <summary>Emoji icon for visual identification</summary>
    public string Icon { get; set; } = "📄";
    
    /// <summary>True for built-in templates, false for user-created</summary>
    public bool IsSystem { get; set; }
    
    /// <summary>Whether template is available for selection</summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// JSON template definition containing page settings, header/body/footer blocks, and styles.
    /// See QuoteTemplateDefinition for schema.
    /// </summary>
    public string TemplateDefinition { get; set; } = "{}";
    
    /// <summary>Base64-encoded PNG thumbnail for visual preview (optional)</summary>
    public string? ThumbnailBase64 { get; set; }
    
    /// <summary>Display order in template selector</summary>
    public int SortOrder { get; set; }
    
    // === Audit Properties (IAuditableEntity) ===
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedByUserId { get; set; }
    public string? ModifiedByUserId { get; set; }
    
    // === Navigation Properties ===
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
}
