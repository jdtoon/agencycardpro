using AgencyCardPro.Data;
using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Modules.Branding.Events;
using AgencyCardPro.Modules.Branding.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Branding.Controllers;

/// <summary>
/// Controller for dynamic branding assets (CSS, logo, etc.) and agency settings management.
/// </summary>
[Authorize]
public class BrandingController : SwapController
{
    private readonly AppDbContext _context;
    
    public BrandingController(AppDbContext context)
    {
        _context = context;
    }
    
    // ===== AGENCY SETTINGS =====
    
    [HttpGet]
    public async Task<IActionResult> AgencySettings()
    {
        // Get or create the singleton agency settings
        var settings = await _context.AgencySettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new AgencySettings();
            _context.AgencySettings.Add(settings);
            await _context.SaveChangesAsync();
        }
        
        return PartialView(BrandingViews.Partials.AgencySettings, settings);
    }
    
    [HttpPost]
    public async Task<IActionResult> SaveCompanyInfo(
        string agencyName, string? logoUrl, string? address, 
        string? phone, string? email, string? website)
    {
        if (string.IsNullOrWhiteSpace(agencyName))
        {
            return SwapResponse()
                .WithErrorToast("Agency name is required")
                .Build();
        }
        
        var settings = await GetOrCreateSettings();
        
        settings.AgencyName = agencyName;
        settings.LogoUrl = logoUrl;
        settings.Address = address;
        settings.Phone = phone;
        settings.Email = email;
        settings.Website = website;
        settings.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return SwapResponse()
            .WithSuccessToast("Company information saved")
            .WithTrigger(BrandingEvents.Agency.Updated)
            .Build();
    }
    
    [HttpPost]
    public async Task<IActionResult> SaveBrandingColors(string? primaryColor, string? secondaryColor)
    {
        var settings = await GetOrCreateSettings();
        
        settings.PrimaryColor = primaryColor ?? "#10B981";
        settings.SecondaryColor = secondaryColor ?? "#064E3B";
        settings.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return SwapResponse()
            .WithSuccessToast("Branding colors saved")
            .WithTrigger(BrandingEvents.Agency.Updated)
            .Build();
    }
    
    [HttpPost]
    public async Task<IActionResult> SavePdfSettings(
        string? defaultPdfTemplate, string? pdfFontFamily,
        bool pdfShowLogo, bool pdfShowImages, bool pdfShowMealPlan, bool pdfShowFooter,
        string? pdfFooterText)
    {
        var settings = await GetOrCreateSettings();
        
        settings.DefaultPdfTemplate = defaultPdfTemplate ?? "grid";
        settings.PdfFontFamily = pdfFontFamily ?? "default";
        settings.PdfShowLogo = pdfShowLogo;
        settings.PdfShowImages = pdfShowImages;
        settings.PdfShowMealPlan = pdfShowMealPlan;
        settings.PdfShowFooter = pdfShowFooter;
        settings.PdfFooterText = pdfFooterText;
        settings.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return SwapResponse()
            .WithSuccessToast("PDF settings saved")
            .WithTrigger(BrandingEvents.Agency.Updated)
            .Build();
    }
    
    [HttpPost]
    public async Task<IActionResult> SaveQuoteNumbering(
        string? quotePrefix, string? quoteNumberFormat,
        int nextQuoteSequence, bool quoteResetSequenceYearly)
    {
        var settings = await GetOrCreateSettings();
        
        settings.QuotePrefix = quotePrefix ?? "QT";
        settings.QuoteNumberFormat = quoteNumberFormat ?? "{PREFIX}-{YEAR}-{SEQ:4}";
        settings.NextQuoteSequence = Math.Max(1, nextQuoteSequence);
        settings.QuoteResetSequenceYearly = quoteResetSequenceYearly;
        settings.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return SwapResponse()
            .WithSuccessToast("Quote numbering settings saved")
            .WithTrigger(BrandingEvents.Agency.Updated)
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> SaveInvoiceNumbering(
        string? invoicePrefix, string? invoiceNumberFormat,
        int nextInvoiceSequence, bool invoiceResetSequenceYearly)
    {
        var settings = await GetOrCreateSettings();
        
        settings.InvoicePrefix = invoicePrefix ?? "INV-";
        settings.InvoiceNumberFormat = invoiceNumberFormat ?? "{PREFIX}{YEAR}-{SEQ:4}";
        settings.NextInvoiceSequence = Math.Max(1, nextInvoiceSequence);
        settings.InvoiceResetSequenceYearly = invoiceResetSequenceYearly;
        settings.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return SwapResponse()
            .WithSuccessToast("Invoice numbering settings saved")
            .WithTrigger(BrandingEvents.Agency.Updated)
            .Build();
    }
    
    [HttpPost]
    public async Task<IActionResult> SaveRateCardRules(
        RateCardActivationMode rateCardActivationMode,
        bool rateCardRequireValidityDates,
        DateOverlapHandling rateCardOverlapHandling,
        bool rateCardAutoArchiveExpired)
    {
        var settings = await GetOrCreateSettings();
        
        settings.RateCardActivationMode = rateCardActivationMode;
        settings.RateCardRequireValidityDates = rateCardRequireValidityDates;
        settings.RateCardOverlapHandling = rateCardOverlapHandling;
        settings.RateCardAutoArchiveExpired = rateCardAutoArchiveExpired;
        settings.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return SwapResponse()
            .WithSuccessToast("Rate card rules saved")
            .WithTrigger(BrandingEvents.Agency.Updated)
            .Build();
    }
    
    // Legacy endpoint for backwards compatibility
    [HttpPost]
    public async Task<IActionResult> SaveAgencySettings(AgencySettings model)
    {
        if (string.IsNullOrWhiteSpace(model.AgencyName))
        {
            return SwapResponse()
                .WithErrorToast("Agency name is required")
                .Build();
        }
        
        var settings = await GetOrCreateSettings();
        
        // Update all properties
        settings.AgencyName = model.AgencyName;
        settings.LogoUrl = model.LogoUrl;
        settings.Address = model.Address;
        settings.Phone = model.Phone;
        settings.Email = model.Email;
        settings.Website = model.Website;
        settings.PrimaryColor = model.PrimaryColor ?? "#10B981";
        settings.SecondaryColor = model.SecondaryColor ?? "#064E3B";
        settings.DefaultPdfTemplate = model.DefaultPdfTemplate ?? "grid";
        settings.PdfFontFamily = model.PdfFontFamily ?? "default";
        settings.PdfShowLogo = model.PdfShowLogo;
        settings.PdfShowImages = model.PdfShowImages;
        settings.PdfShowMealPlan = model.PdfShowMealPlan;
        settings.PdfShowFooter = model.PdfShowFooter;
        settings.PdfFooterText = model.PdfFooterText;
        settings.QuotePrefix = model.QuotePrefix ?? "QT";
        settings.QuoteNumberFormat = model.QuoteNumberFormat ?? "{PREFIX}-{YEAR}-{SEQ:4}";
        settings.NextQuoteSequence = Math.Max(1, model.NextQuoteSequence);
        settings.QuoteResetSequenceYearly = model.QuoteResetSequenceYearly;
        settings.InvoicePrefix = model.InvoicePrefix ?? "INV-";
        settings.RateCardActivationMode = model.RateCardActivationMode;
        settings.RateCardRequireValidityDates = model.RateCardRequireValidityDates;
        settings.RateCardOverlapHandling = model.RateCardOverlapHandling;
        settings.RateCardAutoArchiveExpired = model.RateCardAutoArchiveExpired;
        settings.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return SwapResponse()
            .WithSuccessToast("All settings saved")
            .WithTrigger(BrandingEvents.Agency.Updated)
            .Build();
    }
    
    private async Task<AgencySettings> GetOrCreateSettings()
    {
        var settings = await _context.AgencySettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new AgencySettings();
            _context.AgencySettings.Add(settings);
        }
        return settings;
    }
    
    // ===== BRANDING ASSETS =====
    
    /// <summary>
    /// Returns dynamic CSS variables based on agency settings.
    /// No caching - always fresh for immediate theme updates.
    /// </summary>
    [AllowAnonymous]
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
