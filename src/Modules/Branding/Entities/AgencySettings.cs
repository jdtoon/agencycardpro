namespace AgencyCardPro.Modules.Branding.Entities;

/// <summary>
/// Singleton entity for agency branding and configuration.
/// Only one record should exist in the database.
/// </summary>
public class AgencySettings
{
    public int Id { get; set; }
    
    // Company Information
    public string AgencyName { get; set; } = "Travel Agency";
    public string? LogoUrl { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    
    // Branding
    public string PrimaryColor { get; set; } = "#10B981";    // Emerald 500
    public string SecondaryColor { get; set; } = "#064E3B";  // Emerald 900 (sidebar)
    
    // PDF Defaults
    public string? PdfFooterText { get; set; } = "Terms & Conditions Apply. Rates are subject to availability.";
    public string? PdfHeaderHtml { get; set; }  // Optional custom header HTML
    
    // PDF Template Settings
    public string DefaultPdfTemplate { get; set; } = "grid";  // grid, list, compact, modern, elegant
    public string PdfFontFamily { get; set; } = "default";    // default, serif, modern
    public bool PdfShowLogo { get; set; } = true;
    public bool PdfShowImages { get; set; } = true;
    public bool PdfShowMealPlan { get; set; } = true;
    public bool PdfShowFooter { get; set; } = true;
    
    // Rate Card Rules
    public RateCardActivationMode RateCardActivationMode { get; set; } = RateCardActivationMode.SingleActive;
    public bool RateCardRequireValidityDates { get; set; } = false;
    public DateOverlapHandling RateCardOverlapHandling { get; set; } = DateOverlapHandling.Allow;
    public bool RateCardAutoArchiveExpired { get; set; } = false;
    
    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// How rate card activation behaves when other rate cards exist for the same inventory item.
/// </summary>
public enum RateCardActivationMode
{
    /// <summary>Auto-archive other active rate cards for the same inventory item when activating.</summary>
    SingleActive,
    /// <summary>Allow multiple active rate cards for the same inventory item.</summary>
    MultipleActive
}

/// <summary>
/// How to handle overlapping date ranges when multiple rate cards are active.
/// </summary>
public enum DateOverlapHandling
{
    /// <summary>No restriction on overlapping dates.</summary>
    Allow,
    /// <summary>Show warning but allow activation.</summary>
    Warn,
    /// <summary>Block activation if dates overlap.</summary>
    Block
}
