using System.Security.Claims;
using AgencyCardPro.Data;
using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Modules.Email.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.Quotes.Services;
using AgencyCardPro.Modules.Quotes.Views;
using AgencyCardPro.Services;
using Amazon;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;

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

/// <summary>
/// Email service implementation using Amazon SES.
/// </summary>
public class SesEmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly AppDbContext _db;
    private readonly IQuoteService _quoteService;
    private readonly BrowserService _browserService;
    private readonly ViewRenderService _viewRenderService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<SesEmailService> _logger;
    
    public SesEmailService(
        IOptions<EmailSettings> settings,
        AppDbContext db,
        IQuoteService quoteService,
        BrowserService browserService,
        ViewRenderService viewRenderService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<SesEmailService> logger)
    {
        _settings = settings.Value;
        _db = db;
        _quoteService = quoteService;
        _browserService = browserService;
        _viewRenderService = viewRenderService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }
    
    public bool IsConfigured => !string.IsNullOrEmpty(_settings.FromEmail);
    
    public async Task<EmailResult> SendEmailAsync(
        string to, 
        string subject, 
        string htmlBody, 
        List<EmailAttachment>? attachments = null)
    {
        if (!IsConfigured)
        {
            return EmailResult.Failed("Email is not configured");
        }
        
        try
        {
            // Build the MIME message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            
            var builder = new BodyBuilder
            {
                HtmlBody = htmlBody
            };
            
            // Add attachments
            if (attachments != null)
            {
                foreach (var attachment in attachments)
                {
                    builder.Attachments.Add(attachment.FileName, attachment.Content, ContentType.Parse(attachment.ContentType));
                }
            }
            
            message.Body = builder.ToMessageBody();
            
            // Convert to raw format for SES
            using var memoryStream = new MemoryStream();
            await message.WriteToAsync(memoryStream);
            memoryStream.Position = 0;
            
            // Send via SES
            using var client = CreateSesClient();
            
            var request = new SendRawEmailRequest
            {
                RawMessage = new RawMessage(memoryStream)
            };
            
            var response = await client.SendRawEmailAsync(request);
            
            _logger.LogInformation("Email sent successfully to {To}, MessageId: {MessageId}", to, response.MessageId);
            
            return EmailResult.Succeeded(response.MessageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To}", to);
            return EmailResult.Failed(ex.Message);
        }
    }
    
    public async Task<EmailResult> SendQuoteEmailAsync(SendQuoteEmailRequest request)
    {
        // Get quote with details
        var quote = await _db.Quotes
            .Include(q => q.QuoteRateCards)
            .FirstOrDefaultAsync(q => q.Id == request.QuoteId);
            
        if (quote == null)
        {
            return EmailResult.Failed("Quote not found");
        }
        
        // Get agency settings for branding
        var agencySettings = await _db.AgencySettings.FirstOrDefaultAsync() ?? new AgencySettings();
        
        // Prepare subject
        var subject = request.Subject ?? _settings.DefaultSubjectTemplate
            .Replace("{ReferenceNumber}", quote.ReferenceNumber)
            .Replace("{ClientName}", quote.ClientName)
            .Replace("{AgencyName}", agencySettings.AgencyName);
        
        // Generate email HTML
        var emailModel = new QuoteEmailTemplateModel
        {
            AgencyName = agencySettings.AgencyName,
            AgencyLogo = agencySettings.LogoUrl,
            PrimaryColor = agencySettings.PrimaryColor,
            ClientName = quote.ClientName,
            ReferenceNumber = quote.ReferenceNumber,
            CustomMessage = request.CustomMessage,
            ValidUntil = quote.ValidUntil,
            AgencyEmail = agencySettings.Email,
            AgencyPhone = agencySettings.Phone,
            AgencyWebsite = agencySettings.Website
        };
        
        var htmlBody = await _viewRenderService.RenderToStringAsync("Email/_QuoteEmailTemplate", emailModel);
        
        // Generate PDF attachment if enabled
        List<EmailAttachment>? attachments = null;
        
        if (_settings.AttachPdf)
        {
            try
            {
                var pdfBytes = await GenerateQuotePdfAsync(quote);
                
                // Check size limit
                var sizeMb = pdfBytes.Length / (1024.0 * 1024.0);
                if (sizeMb > _settings.MaxAttachmentSizeMb)
                {
                    _logger.LogWarning("PDF attachment too large ({SizeMb:F2}MB), skipping attachment", sizeMb);
                }
                else
                {
                    attachments = new List<EmailAttachment>
                    {
                        new()
                        {
                            FileName = $"{quote.ReferenceNumber}.pdf",
                            Content = pdfBytes,
                            ContentType = "application/pdf"
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate PDF for quote {QuoteId}", quote.Id);
                // Continue without attachment
            }
        }
        
        // Get current user ID
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        // Log the email attempt
        var emailLog = new QuoteEmailLog
        {
            QuoteId = quote.Id,
            ToEmail = request.ToEmail,
            Subject = subject,
            CustomMessage = request.CustomMessage,
            Status = EmailStatus.Pending,
            SentByUserId = userId
        };
        
        _db.Set<QuoteEmailLog>().Add(emailLog);
        await _db.SaveChangesAsync();
        
        // Send the email
        var result = await SendEmailAsync(request.ToEmail, subject, htmlBody, attachments);
        
        // Update log status
        emailLog.Status = result.Success ? EmailStatus.Sent : EmailStatus.Failed;
        emailLog.ErrorMessage = result.ErrorMessage;
        emailLog.SentAt = DateTime.UtcNow;
        
        await _db.SaveChangesAsync();
        
        // Update quote status to Sent if it was Draft
        if (result.Success && quote.Status == QuoteStatus.Draft)
        {
            quote.Status = QuoteStatus.Sent;
            await _db.SaveChangesAsync();
        }
        
        return result;
    }
    
    public async Task<List<QuoteEmailLogDto>> GetEmailHistoryAsync(int quoteId)
    {
        return await _db.Set<QuoteEmailLog>()
            .Include(e => e.SentBy)
            .Where(e => e.QuoteId == quoteId)
            .OrderByDescending(e => e.SentAt)
            .Select(e => new QuoteEmailLogDto
            {
                Id = e.Id,
                QuoteId = e.QuoteId,
                ToEmail = e.ToEmail,
                Subject = e.Subject,
                CustomMessage = e.CustomMessage,
                Status = e.Status,
                ErrorMessage = e.ErrorMessage,
                SentAt = e.SentAt,
                SentByName = e.SentBy != null ? e.SentBy.FullName : null
            })
            .ToListAsync();
    }
    
    public async Task<QuoteEmailModalDto?> GetEmailModalDataAsync(int quoteId)
    {
        var quote = await _db.Quotes
            .Include(q => q.Client)
            .FirstOrDefaultAsync(q => q.Id == quoteId);
        if (quote == null) return null;
        
        var agencySettings = await _db.AgencySettings.FirstOrDefaultAsync() ?? new AgencySettings();
        
        var subject = _settings.DefaultSubjectTemplate
            .Replace("{ReferenceNumber}", quote.ReferenceNumber)
            .Replace("{ClientName}", quote.ClientName)
            .Replace("{AgencyName}", agencySettings.AgencyName);
        
        // Fall back to Client.Email if Quote.ClientEmail is empty
        var clientEmail = !string.IsNullOrEmpty(quote.ClientEmail) 
            ? quote.ClientEmail 
            : quote.Client?.Email;
        
        return new QuoteEmailModalDto
        {
            QuoteId = quote.Id,
            ReferenceNumber = quote.ReferenceNumber,
            ClientName = quote.ClientName,
            ClientEmail = clientEmail,
            DefaultSubject = subject,
            DefaultMessage = null
        };
    }
    
    private AmazonSimpleEmailServiceClient CreateSesClient()
    {
        var region = RegionEndpoint.GetBySystemName(_settings.AwsRegion);
        
        if (!string.IsNullOrEmpty(_settings.AwsAccessKey) && !string.IsNullOrEmpty(_settings.AwsSecretKey))
        {
            return new AmazonSimpleEmailServiceClient(_settings.AwsAccessKey, _settings.AwsSecretKey, region);
        }
        
        // Use default credentials (IAM role, instance profile, etc.)
        return new AmazonSimpleEmailServiceClient(region);
    }
    
    private async Task<byte[]> GenerateQuotePdfAsync(Quote quote)
    {
        var config = new QuoteConfigDto
        {
            RateCardIds = quote.QuoteRateCards.Select(qrc => qrc.RateCardId).ToList(),
            GroupBy = quote.GroupBy,
            ClientName = quote.ClientName,
            ClientEmail = quote.ClientEmail,
            ClientPhone = quote.ClientPhone,
            ValidUntil = quote.ValidUntil,
            OutputCurrency = quote.OutputCurrency,
            MarkupPercentage = quote.MarkupPercentage,
            TemplateLayout = quote.TemplateLayout,
            ShowImages = quote.ShowImages,
            ShowMealPlan = quote.ShowMealPlan,
            ShowFooter = quote.ShowFooter,
            ShowRoomDescriptions = quote.ShowRoomDescriptions,
            Notes = quote.Notes,
            TravelStartDate = quote.TravelStartDate,
            TravelEndDate = quote.TravelEndDate,
            FilterByTravelDates = quote.FilterByTravelDates,
            ItemOverrides = quote.ItemOverrides ?? "{}"
        };
        
        var viewModel = await _quoteService.BuildPreviewViewModelAsync(config);
        viewModel.ReferenceNumber = quote.ReferenceNumber;
        
        var templateName = config.TemplateLayout switch
        {
            "list" => QuoteViews.PdfTemplateList,
            "compact" => QuoteViews.PdfTemplateCompact,
            "modern" => QuoteViews.PdfTemplateModern,
            "elegant" => QuoteViews.PdfTemplateElegant,
            "executive" => QuoteViews.PdfTemplateExecutive,
            _ => QuoteViews.PdfTemplateGrid
        };
        
        var html = await _viewRenderService.RenderToStringAsync($"Quote/{templateName}", viewModel);
        return await _browserService.GeneratePdfAsync(html);
    }
}

/// <summary>
/// Model for rendering the email template.
/// </summary>
public class QuoteEmailTemplateModel
{
    public required string AgencyName { get; set; }
    public string? AgencyLogo { get; set; }
    public required string PrimaryColor { get; set; }
    public required string ClientName { get; set; }
    public required string ReferenceNumber { get; set; }
    public string? CustomMessage { get; set; }
    public DateOnly? ValidUntil { get; set; }
    public string? AgencyEmail { get; set; }
    public string? AgencyPhone { get; set; }
    public string? AgencyWebsite { get; set; }
}
