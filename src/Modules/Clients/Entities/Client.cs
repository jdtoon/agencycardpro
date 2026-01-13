using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Quotes.Entities;

namespace AgencyCardPro.Modules.Clients.Entities;

/// <summary>
/// Client type enumeration.
/// </summary>
public enum ClientType
{
    /// <summary>Individual consumer/traveler</summary>
    Individual = 0,
    
    /// <summary>Company/tour operator account</summary>
    Company = 1
}

/// <summary>
/// Client account status.
/// </summary>
public enum ClientStatus
{
    /// <summary>Active account (default)</summary>
    Active = 0,
    
    /// <summary>On hold (temporary pause)</summary>
    OnHold = 1,
    
    /// <summary>Suspended (credit issue or violation)</summary>
    Suspended = 2,
    
    /// <summary>Archived (no longer doing business)</summary>
    Archived = 3
}

/// <summary>
/// Client entity for storing customer information.
/// Links to quotes for history tracking.
/// Supports both individual and company (B2B) accounts.
/// </summary>
public class Client : IAuditableEntity
{
    public int Id { get; set; }
    
    /// <summary>Client's full name</summary>
    public required string Name { get; set; }
    
    /// <summary>Company or organization name</summary>
    public string? Company { get; set; }
    
    /// <summary>Primary email address</summary>
    public string? Email { get; set; }
    
    /// <summary>Primary phone number</summary>
    public string? Phone { get; set; }
    
    /// <summary>Full address</summary>
    public string? Address { get; set; }
    
    /// <summary>Country of residence</summary>
    public string? Country { get; set; }
    
    /// <summary>Internal notes about the client</summary>
    public string? Notes { get; set; }
    
    // === B2B Company Account Fields (Phase 2B) ===
    
    /// <summary>Client type (Individual or Company)</summary>
    public ClientType ClientType { get; set; } = ClientType.Individual;
    
    /// <summary>Account status (Active/OnHold/Suspended/Archived)</summary>
    public ClientStatus Status { get; set; } = ClientStatus.Active;
    
    /// <summary>Credit term in days (e.g., Net 30). Null means cash/prepayment required.</summary>
    public int? CreditTermDays { get; set; }
    
    /// <summary>Credit limit in the preferred currency. Null means no limit.</summary>
    public decimal? CreditLimit { get; set; }
    
    /// <summary>Preferred currency code for invoicing and statements</summary>
    public string? PreferredCurrencyCode { get; set; }
    
    // === Pricing Tier (Phase 2D) ===
    
    /// <summary>Pricing tier for default markup rates (optional)</summary>
    public int? PricingTierId { get; set; }
    
    // === Audit Properties (IAuditableEntity) ===
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedByUserId { get; set; }
    public string? ModifiedByUserId { get; set; }
    
    // === Navigation Properties ===
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? ModifiedBy { get; set; }
    
    /// <summary>All quotes associated with this client</summary>
    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
    
    /// <summary>Multiple contacts for this client (Phase 2C)</summary>
    public ICollection<ClientContact> Contacts { get; set; } = new List<ClientContact>();
    
    /// <summary>Pricing tier for default markups (Phase 2D)</summary>
    public PricingTier? PricingTier { get; set; }
}
