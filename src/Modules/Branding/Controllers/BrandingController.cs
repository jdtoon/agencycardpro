using AgencyCardPro.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Branding.Controllers;

/// <summary>
/// Controller for dynamic branding assets (CSS, logo, etc.)
/// </summary>
public class BrandingController : Controller
{
    private readonly AppDbContext _context;
    
    public BrandingController(AppDbContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Returns dynamic CSS variables based on agency settings.
    /// No caching - always fresh for immediate theme updates.
    /// </summary>
    [HttpGet("/branding/theme.css")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ThemeCss()
    {
        var settings = await _context.AgencySettings.FirstOrDefaultAsync();
        
        var primaryColor = settings?.PrimaryColor ?? "#10B981";
        var secondaryColor = settings?.SecondaryColor ?? "#064E3B";
        
        // Generate darker/lighter variants
        var primaryDark = DarkenColor(primaryColor, 0.15);
        var primaryLight = LightenColor(primaryColor, 0.85);
        
        var css = $@":root {{
    --primary: {primaryColor};
    --primary-dark: {primaryDark};
    --primary-light: {primaryLight};
    --secondary: {secondaryColor};
}}";
        
        return Content(css, "text/css");
    }
    
    /// <summary>
    /// Returns agency settings as JSON for client-side use.
    /// </summary>
    [HttpGet("/branding/settings.json")]
    public async Task<IActionResult> SettingsJson()
    {
        var settings = await _context.AgencySettings.FirstOrDefaultAsync();
        
        if (settings == null)
        {
            return Json(new { 
                AgencyName = "Travel Agency",
                PrimaryColor = "#10B981",
                SecondaryColor = "#064E3B"
            });
        }
        
        return Json(new {
            settings.AgencyName,
            settings.LogoUrl,
            settings.PrimaryColor,
            settings.SecondaryColor,
            settings.Phone,
            settings.Email,
            settings.Website
        });
    }
    
    #region Color Helpers
    
    private static string DarkenColor(string hex, double factor)
    {
        if (!TryParseHex(hex, out var r, out var g, out var b))
            return hex;
            
        r = (int)(r * (1 - factor));
        g = (int)(g * (1 - factor));
        b = (int)(b * (1 - factor));
        
        return $"#{r:X2}{g:X2}{b:X2}";
    }
    
    private static string LightenColor(string hex, double factor)
    {
        if (!TryParseHex(hex, out var r, out var g, out var b))
            return hex;
            
        r = (int)(r + (255 - r) * factor);
        g = (int)(g + (255 - g) * factor);
        b = (int)(b + (255 - b) * factor);
        
        return $"#{Math.Min(255, r):X2}{Math.Min(255, g):X2}{Math.Min(255, b):X2}";
    }
    
    private static bool TryParseHex(string hex, out int r, out int g, out int b)
    {
        r = g = b = 0;
        if (string.IsNullOrEmpty(hex) || hex.Length != 7 || hex[0] != '#')
            return false;
            
        try
        {
            r = Convert.ToInt32(hex.Substring(1, 2), 16);
            g = Convert.ToInt32(hex.Substring(3, 2), 16);
            b = Convert.ToInt32(hex.Substring(5, 2), 16);
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    #endregion
}
