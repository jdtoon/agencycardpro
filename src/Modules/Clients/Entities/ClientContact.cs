namespace AgencyCardPro.Modules.Clients.Entities;

/// <summary>
/// Represents a contact person for a client (company account).
/// Supports multiple contacts per client with primary contact designation.
/// </summary>
public class ClientContact
{
    public int Id { get; set; }
    
    /// <summary>Foreign key to parent client</summary>
    public int ClientId { get; set; }
    
    /// <summary>Contact's full name</summary>
    public required string Name { get; set; }
    
    /// <summary>Job title or role</summary>
    public string? Title { get; set; }
    
    /// <summary>Contact email address</summary>
    public string? Email { get; set; }
    
    /// <summary>Contact phone number</summary>
    public string? Phone { get; set; }
    
    /// <summary>Whether this is the primary contact for the client</summary>
    public bool IsPrimary { get; set; }
    
    /// <summary>Should receive quotes by default</summary>
    public bool ReceivesQuotes { get; set; } = true;
    
    /// <summary>Should receive invoices by default</summary>
    public bool ReceivesInvoices { get; set; } = true;
    
    /// <summary>Should receive booking confirmations</summary>
    public bool ReceivesBookingConfirmations { get; set; } = true;
    
    /// <summary>Internal notes about this contact</summary>
    public string? Notes { get; set; }
    
    /// <summary>When this contact was created</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>When this contact was last updated</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // === Navigation Properties ===
    
    /// <summary>Parent client this contact belongs to</summary>
    public Client Client { get; set; } = null!;
}
