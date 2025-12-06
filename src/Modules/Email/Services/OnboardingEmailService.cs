using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Data;
using AgencyCardPro.Services;
using AgencyCardPro.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AgencyCardPro.Modules.Email.Services;

/// <summary>
/// Configuration for onboarding emails sent on first setup.
/// </summary>
public class OnboardingSettings
{
    public const string SectionName = "Onboarding";
    
    /// <summary>
    /// The client's email address to receive onboarding notifications.
    /// </summary>
    public string ClientEmail { get; set; } = "";
    
    /// <summary>
    /// The client's name for personalization.
    /// </summary>
    public string ClientName { get; set; } = "";
    
    /// <summary>
    /// Whether to send onboarding email on first setup.
    /// </summary>
    public bool SendOnboardingEmail { get; set; } = true;
}

/// <summary>
/// Service for sending onboarding emails to new clients.
/// </summary>
public interface IOnboardingEmailService
{
    /// <summary>
    /// Sends the welcome/onboarding email if this is the first setup.
    /// Only sends once - tracks via a marker in the database.
    /// </summary>
    /// <param name="adminCredentials">Optional admin credentials to include in the email.</param>
    Task SendOnboardingEmailIfFirstSetupAsync(AdminCredentials? adminCredentials = null);
}

/// <summary>
/// Implementation of onboarding email service.
/// </summary>
public class OnboardingEmailService : IOnboardingEmailService
{
    private readonly IEmailService _emailService;
    private readonly OnboardingSettings _settings;
    private readonly AppDbContext _db;
    private readonly ViewRenderService _viewRenderService;
    private readonly ILogger<OnboardingEmailService> _logger;

    public OnboardingEmailService(
        IEmailService emailService,
        IOptions<OnboardingSettings> settings,
        AppDbContext db,
        ViewRenderService viewRenderService,
        ILogger<OnboardingEmailService> logger)
    {
        _emailService = emailService;
        _settings = settings.Value;
        _db = db;
        _viewRenderService = viewRenderService;
        _logger = logger;
    }

    public async Task SendOnboardingEmailIfFirstSetupAsync(AdminCredentials? adminCredentials = null)
    {
        // Check if onboarding is configured and enabled
        if (!_settings.SendOnboardingEmail || 
            string.IsNullOrWhiteSpace(_settings.ClientEmail))
        {
            _logger.LogDebug("Onboarding email skipped - not configured");
            return;
        }

        // Check if email service is configured
        if (!_emailService.IsConfigured)
        {
            _logger.LogWarning("Onboarding email skipped - email service not configured");
            return;
        }

        // Check if we've already sent the onboarding email
        var alreadySent = await _db.SystemSettings
            .AnyAsync(s => s.Key == "OnboardingEmailSent");

        if (alreadySent)
        {
            _logger.LogDebug("Onboarding email already sent previously");
            return;
        }

        try
        {
            // Get agency settings for branding
            var agencySettings = await _db.AgencySettings.FirstOrDefaultAsync() 
                ?? new AgencySettings();

            // Build the onboarding email
            var model = new OnboardingEmailModel
            {
                ClientName = _settings.ClientName,
                AgencyName = agencySettings.AgencyName,
                AgencyLogo = agencySettings.LogoUrl,
                PrimaryColor = agencySettings.PrimaryColor,
                AdminEmail = adminCredentials?.Email ?? "admin@agency.local",
                AdminPassword = adminCredentials?.Password,
                SetupDate = DateTime.UtcNow,
                Features = new List<string>
                {
                    "Create and manage rate cards for hotels, activities, and transfers",
                    "Build professional PDF quotes with multiple template options",
                    "Track clients and manage your contact database",
                    "Send quotes directly via email with PDF attachments",
                    "Full audit trail of all changes"
                }
            };

            var htmlBody = await _viewRenderService.RenderToStringAsync(
                "Email/_OnboardingEmailTemplate", model);

            var subject = $"Welcome to {agencySettings.AgencyName} - Your AgencyCardPro is Ready!";

            var result = await _emailService.SendEmailAsync(
                _settings.ClientEmail,
                subject,
                htmlBody);

            if (result.Success)
            {
                // Mark as sent so we don't send again
                _db.SystemSettings.Add(new SystemSetting
                {
                    Key = "OnboardingEmailSent",
                    Value = DateTime.UtcNow.ToString("O")
                });
                await _db.SaveChangesAsync();

                _logger.LogInformation(
                    "Onboarding email sent successfully to {Email}", 
                    _settings.ClientEmail);
            }
            else
            {
                _logger.LogError(
                    "Failed to send onboarding email: {Error}", 
                    result.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending onboarding email");
            // Don't throw - this shouldn't prevent app startup
        }
    }
}

/// <summary>
/// Model for the onboarding email template.
/// </summary>
public class OnboardingEmailModel
{
    public required string ClientName { get; set; }
    public required string AgencyName { get; set; }
    public string? AgencyLogo { get; set; }
    public required string PrimaryColor { get; set; }
    public required string AdminEmail { get; set; }
    public string? AdminPassword { get; set; }
    public DateTime SetupDate { get; set; }
    public List<string> Features { get; set; } = new();
}

/// <summary>
/// Simple key-value store for system settings.
/// </summary>
public class SystemSetting
{
    public int Id { get; set; }
    public required string Key { get; set; }
    public required string Value { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
