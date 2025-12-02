using AgencyCardPro.Modules.Email.Entities;

namespace AgencyCardPro.Modules.Email.Services;

/// <summary>
/// Email attachment data.
/// </summary>
public class EmailAttachment
{
    public required string FileName { get; set; }
    public required byte[] Content { get; set; }
    public string ContentType { get; set; } = "application/pdf";
}

/// <summary>
/// Request to send a quote via email.
/// </summary>
public class SendQuoteEmailRequest
{
    public int QuoteId { get; set; }
    public required string ToEmail { get; set; }
    public string? Subject { get; set; }
    public string? CustomMessage { get; set; }
}

/// <summary>
/// Result of sending an email.
/// </summary>
public class EmailResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public string? MessageId { get; set; }
    
    public static EmailResult Succeeded(string? messageId = null) => new() { Success = true, MessageId = messageId };
    public static EmailResult Failed(string error) => new() { Success = false, ErrorMessage = error };
}

/// <summary>
/// DTO for displaying email modal.
/// </summary>
public class QuoteEmailModalDto
{
    public int QuoteId { get; set; }
    public required string ReferenceNumber { get; set; }
    public required string ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public required string DefaultSubject { get; set; }
    public string? DefaultMessage { get; set; }
}

/// <summary>
/// DTO for displaying email history.
/// </summary>
public class QuoteEmailLogDto
{
    public int Id { get; set; }
    public int QuoteId { get; set; }
    public required string ToEmail { get; set; }
    public required string Subject { get; set; }
    public string? CustomMessage { get; set; }
    public EmailStatus Status { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime SentAt { get; set; }
    public string? SentByName { get; set; }
    
    public string StatusBadgeClass => Status switch
    {
        EmailStatus.Sent => "badge-success",
        EmailStatus.Failed => "badge-danger",
        _ => "badge-warning"
    };
    
    public string StatusIcon => Status switch
    {
        EmailStatus.Sent => "✓",
        EmailStatus.Failed => "✕",
        _ => "⏳"
    };
}
