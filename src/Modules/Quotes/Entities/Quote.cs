using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.RateCards.Entities;

namespace AgencyCardPro.Modules.Quotes.Entities;

public enum QuoteStatus
{
    Draft,
    Sent,
    Accepted,
    Expired
}

public class Quote : IAuditableEntity
{
    public int Id { get; set; }
    
    // Reference & Status
    public required string ReferenceNumber { get; set; }  // e.g., "QT-2025-0001"
    public QuoteStatus Status { get; set; } = QuoteStatus.Draft;
    
    // Client Link (optional - can link to client database)
    public int? ClientId { get; set; }
    
    // Client Info (stored on quote for history/offline)
    public required string ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public string? ClientPhone { get; set; }
    
    // Pricing
    public string OutputCurrency { get; set; } = "USD";  // Output currency code
    public decimal MarkupPercentage { get; set; } = 10m;
    
    // Display Options
    public string TemplateLayout { get; set; } = "grid";  // "grid", "list", "compact"
    public string GroupBy { get; set; } = "type";  // "type", "destination", "none"
    public bool ShowImages { get; set; } = true;
    public bool ShowMealPlan { get; set; } = true;
    public bool ShowFooter { get; set; } = true;
    public bool ShowRoomDescriptions { get; set; } = false;
    
    // Custom Content
    public string? Notes { get; set; }
    public string? InternalNotes { get; set; }  // Not shown on PDF
    public DateOnly? ValidUntil { get; set; }
    
    // Travel Date Filtering (Sprint 3)
    public DateOnly? TravelStartDate { get; set; }
    public DateOnly? TravelEndDate { get; set; }
    public bool FilterByTravelDates { get; set; } = false;
    
    // Per-Item Customization (Sprint 4) - JSON serialized
    public string? ItemOverrides { get; set; }
    
    // Group Handling (Phase 4)
    public bool IsGroup { get; set; } = false;
    public int? Adults { get; set; }
    public int? Children { get; set; }
    public int? Infants { get; set; }
    public int? FocPax { get; set; }
    public string? FocBasis { get; set; }  // e.g., "1 per 15", "2 per 20"
    
    // Helper: Total pax (all types)
    public int TotalPax => (Adults ?? 0) + (Children ?? 0) + (Infants ?? 0);
    
    // Helper: Paying pax (total minus FOC)
    public int PayingPax => Math.Max(0, TotalPax - (FocPax ?? 0));
    
    // Metadata
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Audit
    public string? CreatedByUserId { get; set; }
    public string? ModifiedByUserId { get; set; }

    // Navigation properties - Rate Cards (new approach)
    public ICollection<QuoteRateCard> QuoteRateCards { get; set; } = new List<QuoteRateCard>();
    
    // Version history
    public ICollection<QuoteVersion> Versions { get; set; } = new List<QuoteVersion>();
    
    // Legacy line items (kept for backward compatibility)
    public ICollection<QuoteLineItem> LineItems { get; set; } = new List<QuoteLineItem>();
    
    // Client navigation
    public Client? Client { get; set; }
    
    // Audit navigation
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
    
    public decimal TotalAmount => LineItems.Sum(x => x.Price);
    
    // Helper to generate reference numbers (fallback for backward compatibility)
    // New quotes should use IQuoteNumberingService instead
    [Obsolete("Use IQuoteNumberingService.GenerateNextReferenceAsync() for proper sequential numbering")]
    public static string GenerateReference()
    {
        var year = DateTime.UtcNow.Year;
        var random = new Random().Next(1000, 9999);
        return $"QT-{year}-{random}";
    }
}

/// <summary>
/// Junction table for many-to-many Quote <-> RateCard relationship.
/// Allows a quote to include multiple rate cards.
/// </summary>
public class QuoteRateCard
{
    public int Id { get; set; }
    public int QuoteId { get; set; }
    public int RateCardId { get; set; }
    public int SortOrder { get; set; }
    
    // Navigation properties
    public Quote? Quote { get; set; }
    public RateCard? RateCard { get; set; }
}

/// <summary>
/// Legacy line item entity - kept for backward compatibility.
/// New quotes should use QuoteRateCard instead.
/// </summary>
public class QuoteLineItem
{
    public int Id { get; set; }
    public int QuoteId { get; set; }
    public int? InventoryItemId { get; set; }
    
    public required string Description { get; set; }
    public int Quantity { get; set; } = 1;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    
    public decimal UnitCost { get; set; }
    public decimal Price { get; set; } // Final price after markup
    
    // Navigation properties
    public Quote? Quote { get; set; }
    public InventoryItem? InventoryItem { get; set; }
}
