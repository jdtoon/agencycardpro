using AgencyCardPro.Modules.Auth.Services;
using AgencyCardPro.Modules.Email.Events;
using AgencyCardPro.Modules.Email.Services;
using AgencyCardPro.Modules.Email.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Email.Controllers;

[Authorize]
public class EmailController : SwapController
{
    private readonly IEmailService _emailService;
    private readonly IPermissionService _permissions;
    
    public EmailController(IEmailService emailService, IPermissionService permissions)
    {
        _emailService = emailService;
        _permissions = permissions;
    }
    
    /// <summary>
    /// Shows the email modal for a quote.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> EmailModal(int quoteId)
    {
        if (!_permissions.CanSendEmail())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to send emails")
                .Build();
        }
        
        if (!_emailService.IsConfigured)
        {
            return SwapResponse()
                .WithErrorToast("Email is not configured. Please configure email settings.")
                .Build();
        }
        
        var model = await _emailService.GetEmailModalDataAsync(quoteId);
        if (model == null)
        {
            return NotFound();
        }
        
        return PartialView(EmailViews.Partials.EmailModal, model);
    }
    
    /// <summary>
    /// Sends an email for a quote.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> SendEmail(
        [FromForm] int quoteId,
        [FromForm] string toEmail,
        [FromForm] string? subject,
        [FromForm] string? customMessage)
    {
        if (!_permissions.CanSendEmail())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to send emails")
                .Build();
        }
        
        if (!_emailService.IsConfigured)
        {
            return SwapResponse()
                .WithErrorToast("Email is not configured")
                .Build();
        }
        
        if (string.IsNullOrWhiteSpace(toEmail))
        {
            return SwapResponse()
                .WithErrorToast("Email address is required")
                .Build();
        }
        
        var request = new SendQuoteEmailRequest
        {
            QuoteId = quoteId,
            ToEmail = toEmail.Trim(),
            Subject = string.IsNullOrWhiteSpace(subject) ? null : subject.Trim(),
            CustomMessage = string.IsNullOrWhiteSpace(customMessage) ? null : customMessage.Trim()
        };
        
        var result = await _emailService.SendQuoteEmailAsync(request);
        
        if (result.Success)
        {
            return SwapResponse()
                .WithTrigger(EmailEvents.Email.Sent, new { quoteId })
                .WithSuccessToast("Email sent successfully")
                .Build();
        }
        
        return SwapResponse()
            .WithTrigger(EmailEvents.Email.Failed)
            .WithErrorToast($"Failed to send email: {result.ErrorMessage}")
            .Build();
    }
    
    /// <summary>
    /// Gets the email history for a quote.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> EmailHistory(int quoteId)
    {
        if (!_permissions.CanViewEmailHistory())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to view email history")
                .Build();
        }
        
        var history = await _emailService.GetEmailHistoryAsync(quoteId);
        ViewData["QuoteId"] = quoteId;
        return PartialView(EmailViews.Partials.EmailHistory, history);
    }
    
    /// <summary>
    /// Resends an email (opens modal with pre-filled data from previous email).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ResendModal(int quoteId, string toEmail)
    {
        if (!_permissions.CanSendEmail())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to send emails")
                .Build();
        }
        
        var model = await _emailService.GetEmailModalDataAsync(quoteId);
        if (model == null)
        {
            return NotFound();
        }
        
        // Override with the email we're resending to
        model.ClientEmail = toEmail;
        
        return PartialView(EmailViews.Partials.EmailModal, model);
    }
}
