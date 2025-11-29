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
    
    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
