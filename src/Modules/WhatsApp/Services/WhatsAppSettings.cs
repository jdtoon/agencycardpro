namespace AgencyCardPro.Modules.WhatsApp.Services;

/// <summary>
/// Configuration for WhatsApp deep link generation.
/// </summary>
public class WhatsAppSettings
{
    public const string SectionName = "WhatsApp";
    
    /// <summary>
    /// Default country code for phone numbers if not specified (e.g., "1" for US, "44" for UK).
    /// Leave empty to require fully qualified international numbers.
    /// </summary>
    public string? DefaultCountryCode { get; set; }
    
    /// <summary>
    /// Whether to use web.whatsapp.com instead of wa.me links.
    /// Web links work better on desktop browsers.
    /// </summary>
    public bool UseWebLinks { get; set; } = false;
}
