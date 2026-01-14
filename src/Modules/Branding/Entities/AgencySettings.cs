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
    
    // Quote Numbering (Sprint 6)
    public string QuotePrefix { get; set; } = "QT";
    public string QuoteNumberFormat { get; set; } = "{PREFIX}-{YEAR}-{SEQ:4}";  // Supports: {PREFIX}, {YEAR}, {MONTH}, {SEQ:N} where N is zero-padding
    public int NextQuoteSequence { get; set; } = 1;
    public bool QuoteResetSequenceYearly { get; set; } = true;
    public int? QuoteSequenceLastResetYear { get; set; }

    // Invoice Numbering
    public string InvoicePrefix { get; set; } = "INV-";
    public string InvoiceNumberFormat { get; set; } = "{PREFIX}{YEAR}-{SEQ:4}"; 
    public int NextInvoiceSequence { get; set; } = 1;
    public bool InvoiceResetSequenceYearly { get; set; } = true;
    public int? InvoiceSequenceLastResetYear { get; set; }
    
    // Timestamps
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Generates the next quote reference number and increments the sequence.
    /// Call SaveChanges() after this to persist the new sequence number.
    /// </summary>
    public string GenerateNextQuoteReference()
    {
        var now = DateTime.UtcNow;
        var currentYear = now.Year;
        
        // Reset sequence yearly if enabled
        if (QuoteResetSequenceYearly && QuoteSequenceLastResetYear != currentYear)
        {
            NextQuoteSequence = 1;
            QuoteSequenceLastResetYear = currentYear;
        }
        
        var sequence = NextQuoteSequence;
        NextQuoteSequence++;
        
        // Parse format string and replace tokens
        var result = QuoteNumberFormat
            .Replace("{PREFIX}", QuotePrefix)
            .Replace("{YEAR}", currentYear.ToString())
            .Replace("{MONTH}", now.Month.ToString("D2"));
        
        // Handle {SEQ:N} pattern for zero-padded sequence
        var seqPattern = System.Text.RegularExpressions.Regex.Match(result, @"\{SEQ:(\d+)\}");
        if (seqPattern.Success)
        {
            var padding = int.Parse(seqPattern.Groups[1].Value);
            result = result.Replace(seqPattern.Value, sequence.ToString($"D{padding}"));
        }
        else if (result.Contains("{SEQ}"))
        {
            result = result.Replace("{SEQ}", sequence.ToString());
        }
        
        return result;
    }
    
    /// <summary>
    /// Previews what the next quote reference would look like without incrementing.
    /// </summary>
    public string PreviewNextQuoteReference()
    {
        var now = DateTime.UtcNow;
        var currentYear = now.Year;
        
        var sequence = NextQuoteSequence;
        if (QuoteResetSequenceYearly && QuoteSequenceLastResetYear != currentYear)
        {
            sequence = 1;
        }
        
        var result = QuoteNumberFormat
            .Replace("{PREFIX}", QuotePrefix)
            .Replace("{YEAR}", currentYear.ToString())
            .Replace("{MONTH}", now.Month.ToString("D2"));
        
        var seqPattern = System.Text.RegularExpressions.Regex.Match(result, @"\{SEQ:(\d+)\}");
        if (seqPattern.Success)
        {
            var padding = int.Parse(seqPattern.Groups[1].Value);
            result = result.Replace(seqPattern.Value, sequence.ToString($"D{padding}"));
        }
        else if (result.Contains("{SEQ}"))
        {
            result = result.Replace("{SEQ}", sequence.ToString());
        }
        
        return result;
    }

    /// <summary>
    /// Generates the next invoice reference number and increments the sequence.
    /// Call SaveChanges() after this to persist the new sequence number.
    /// </summary>
    public string GenerateNextInvoiceReference()
    {
        var now = DateTime.UtcNow;
        var currentYear = now.Year;
        
        // Reset sequence yearly if enabled
        if (InvoiceResetSequenceYearly && InvoiceSequenceLastResetYear != currentYear)
        {
            NextInvoiceSequence = 1;
            InvoiceSequenceLastResetYear = currentYear;
        }
        
        var sequence = NextInvoiceSequence;
        NextInvoiceSequence++;
        
        // Parse format string and replace tokens
        var result = InvoiceNumberFormat
            .Replace("{PREFIX}", InvoicePrefix)
            .Replace("{YEAR}", currentYear.ToString())
            .Replace("{MONTH}", now.Month.ToString("D2"));
        
        // Handle {SEQ:N} pattern for zero-padded sequence
        var seqPattern = System.Text.RegularExpressions.Regex.Match(result, @"\{SEQ:(\d+)\}");
        if (seqPattern.Success)
        {
            var padding = int.Parse(seqPattern.Groups[1].Value);
            result = result.Replace(seqPattern.Value, sequence.ToString($"D{padding}"));
        }
        else if (result.Contains("{SEQ}"))
        {
            result = result.Replace("{SEQ}", sequence.ToString());
        }
        
        return result;
    }

    /// <summary>
    /// Previews what the next invoice reference would look like without incrementing.
    /// </summary>
    public string PreviewNextInvoiceReference()
    {
        var now = DateTime.UtcNow;
        var currentYear = now.Year;
        
        var sequence = NextInvoiceSequence;
        if (InvoiceResetSequenceYearly && InvoiceSequenceLastResetYear != currentYear)
        {
            sequence = 1;
        }
        
        var result = InvoiceNumberFormat
            .Replace("{PREFIX}", InvoicePrefix)
            .Replace("{YEAR}", currentYear.ToString())
            .Replace("{MONTH}", now.Month.ToString("D2"));
        
        var seqPattern = System.Text.RegularExpressions.Regex.Match(result, @"\{SEQ:(\d+)\}");
        if (seqPattern.Success)
        {
            var padding = int.Parse(seqPattern.Groups[1].Value);
            result = result.Replace(seqPattern.Value, sequence.ToString($"D{padding}"));
        }
        else if (result.Contains("{SEQ}"))
        {
            result = result.Replace("{SEQ}", sequence.ToString());
        }
        
        return result;
    }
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
