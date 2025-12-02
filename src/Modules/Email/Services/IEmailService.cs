namespace AgencyCardPro.Modules.Email.Services;

/// <summary>
/// Service for sending emails.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends an email with optional attachments.
    /// </summary>
    Task<EmailResult> SendEmailAsync(
        string to, 
        string subject, 
        string htmlBody, 
        List<EmailAttachment>? attachments = null);
    
    /// <summary>
    /// Sends a quote via email with PDF attachment.
    /// </summary>
    Task<EmailResult> SendQuoteEmailAsync(SendQuoteEmailRequest request);
    
    /// <summary>
    /// Gets the email history for a quote.
    /// </summary>
    Task<List<QuoteEmailLogDto>> GetEmailHistoryAsync(int quoteId);
    
    /// <summary>
    /// Prepares the email modal data for a quote.
    /// </summary>
    Task<QuoteEmailModalDto?> GetEmailModalDataAsync(int quoteId);
    
    /// <summary>
    /// Checks if email sending is configured and available.
    /// </summary>
    bool IsConfigured { get; }
}
