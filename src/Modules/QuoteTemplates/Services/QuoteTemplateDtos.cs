using System.Text.Json.Serialization;

namespace AgencyCardPro.Modules.QuoteTemplates.Services;

/// <summary>
/// Complete template definition stored as JSON in QuotePdfTemplate.TemplateDefinition.
/// Defines page layout, blocks, and styling for PDF generation.
/// </summary>
public class QuoteTemplateDefinition
{
    /// <summary>Page setup (size, orientation, margins)</summary>
    public PageSettings PageSettings { get; set; } = new();
    
    /// <summary>Header section blocks</summary>
    public TemplateSection Header { get; set; } = new();
    
    /// <summary>Body section blocks</summary>
    public TemplateSection Body { get; set; } = new();
    
    /// <summary>Footer section blocks</summary>
    public TemplateSection Footer { get; set; } = new();
    
    /// <summary>Global style settings</summary>
    public TemplateStyles Styles { get; set; } = new();
}

/// <summary>
/// Page configuration for PDF generation.
/// </summary>
public class PageSettings
{
    /// <summary>Page size: A4, Letter, Legal</summary>
    public string Size { get; set; } = "A4";
    
    /// <summary>Page orientation: portrait, landscape</summary>
    public string Orientation { get; set; } = "portrait";
    
    /// <summary>Page margins in mm</summary>
    public PageMargins Margins { get; set; } = new();
}

/// <summary>
/// Page margins in millimeters.
/// </summary>
public class PageMargins
{
    public int Top { get; set; } = 15;
    public int Bottom { get; set; } = 20;
    public int Left { get; set; } = 15;
    public int Right { get; set; } = 15;
}

/// <summary>
/// A section of the template (header, body, or footer).
/// Contains an ordered list of blocks.
/// </summary>
public class TemplateSection
{
    /// <summary>Blocks in this section, rendered in order</summary>
    public List<TemplateBlock> Blocks { get; set; } = new();
}

/// <summary>
/// A single block within a template section.
/// Type determines rendering and available properties.
/// </summary>
public class TemplateBlock
{
    /// <summary>
    /// Block type: logo, text, quoteInfo, clientInfo, inventoryTable, inventoryCards, 
    /// inventoryList, notes, divider, spacer, pageNumber
    /// </summary>
    public string Type { get; set; } = "text";
    
    /// <summary>Position within container: left, center, right, full</summary>
    public string Position { get; set; } = "left";
    
    /// <summary>
    /// Text content (supports variables: {{AgencyName}}, {{ClientName}}, {{ReferenceNumber}}, etc.)
    /// </summary>
    public string? Content { get; set; }
    
    /// <summary>CSS class to apply to block</summary>
    public string? CssClass { get; set; }
    
    /// <summary>Block-specific settings as JSON object</summary>
    public Dictionary<string, object>? Settings { get; set; }
    
    /// <summary>Conditional visibility expression (e.g., "hasNotes", "hasImages")</summary>
    public string? ShowWhen { get; set; }
}

/// <summary>
/// Global style settings for the template.
/// </summary>
public class TemplateStyles
{
    /// <summary>Primary brand color (hex)</summary>
    public string PrimaryColor { get; set; } = "#2563EB";
    
    /// <summary>Secondary color for accents (hex)</summary>
    public string SecondaryColor { get; set; } = "#10B981";
    
    /// <summary>Font family for body text</summary>
    public string FontFamily { get; set; } = "Segoe UI, Tahoma, Geneva, Verdana, sans-serif";
    
    /// <summary>Base font size in px</summary>
    public int FontSize { get; set; } = 11;
    
    /// <summary>Header style preset: modern, classic, minimal</summary>
    public string HeaderStyle { get; set; } = "modern";
    
    /// <summary>Table style preset: grid, striped, minimal</summary>
    public string TableStyle { get; set; } = "grid";
    
    /// <summary>Card style preset: shadow, border, minimal</summary>
    public string CardStyle { get; set; } = "shadow";
    
    /// <summary>Custom CSS to inject</summary>
    public string? CustomCss { get; set; }
}

// =============================================================================
// DTOs for API and UI
// =============================================================================

/// <summary>
/// DTO for template listing.
/// </summary>
public class QuoteTemplateListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; }
    public string? ThumbnailBase64 { get; set; }
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedByName { get; set; }
}

/// <summary>
/// DTO for template selection in Quote Builder.
/// </summary>
public class QuoteTemplateSelectDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ThumbnailBase64 { get; set; }
    
    /// <summary>
    /// Indicates if this is a legacy built-in template (grid, list, etc.)
    /// or a custom template from the database.
    /// </summary>
    public bool IsLegacy { get; set; }
    
    /// <summary>For legacy templates, the layout code (grid, list, compact, etc.)</summary>
    public string? LegacyLayout { get; set; }
}

/// <summary>
/// DTO for creating/updating a template.
/// </summary>
public class QuoteTemplateCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Icon { get; set; } = "📄";
    public bool IsActive { get; set; } = true;
    public QuoteTemplateDefinition Definition { get; set; } = new();
}

/// <summary>
/// DTO for template detail/edit view.
/// </summary>
public class QuoteTemplateDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Icon { get; set; } = "📄";
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; }
    public QuoteTemplateDefinition Definition { get; set; } = new();
    public string? ThumbnailBase64 { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Filter for template listing.
/// </summary>
public class QuoteTemplateFilterDto
{
    public bool? IsActive { get; set; }
    public bool? IsSystem { get; set; }
    public string? Search { get; set; }
}
