using AgencyCardPro.Data;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Quotes.Entities;

namespace AgencyCardPro.Modules.Clients.Entities;

/// <summary>
/// Client entity for storing customer information.
/// Links to quotes for history tracking.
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
}
