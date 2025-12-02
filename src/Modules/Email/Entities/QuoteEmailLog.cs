using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Quotes.Entities;

namespace AgencyCardPro.Modules.Email.Entities;

/// <summary>
/// Tracks emails sent for quotes.
/// </summary>
public class QuoteEmailLog
{
    public int Id { get; set; }
    
    public int QuoteId { get; set; }
    
    public required string ToEmail { get; set; }
    
    public required string Subject { get; set; }
    
    public string? CustomMessage { get; set; }
    
    public EmailStatus Status { get; set; } = EmailStatus.Pending;
    
    public string? ErrorMessage { get; set; }
    
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    
    public string? SentByUserId { get; set; }
    
    // Navigation properties
    public Quote? Quote { get; set; }
    public ApplicationUser? SentBy { get; set; }
}

public enum EmailStatus
{
    Pending,
    Sent,
    Failed
}
