using AgencyCardPro.Infrastructure;
using AgencyCardPro.Modules.WhatsApp.Events;
using AgencyCardPro.Modules.WhatsApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Modules.WhatsApp.Controllers;

/// <summary>
/// Controller for WhatsApp deep link generation.
/// </summary>
[Authorize]
public class WhatsAppController : SwapController
{
    private readonly IWhatsAppService _whatsAppService;
    private readonly ILogger<WhatsAppController> _logger;
    
    public WhatsAppController(
        IWhatsAppService whatsAppService,
        ILogger<WhatsAppController> logger)
    {
        _whatsAppService = whatsAppService;
        _logger = logger;
    }
    
    /// <summary>
    /// Generates a WhatsApp deep link for booking confirmation and redirects to it.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> BookingConfirmation(int bookingId, int? contactId = null)
    {
        var request = new WhatsAppBookingConfirmationRequest
        {
            BookingId = bookingId,
            ContactId = contactId
        };
        
        var result = await _whatsAppService.GenerateBookingConfirmationLinkAsync(request);
        
        if (!result.Success)
        {
            return SwapResponse()
                .WithErrorToast(result.ErrorMessage ?? "Failed to generate WhatsApp link")
                .Build();
        }
        
        // Redirect to WhatsApp deep link (will open in new tab via target="_blank" in view)
        return Redirect(result.DeepLink!);
    }
    
    /// <summary>
    /// Generates a WhatsApp deep link for supplier reminder and redirects to it.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SupplierReminder(int bookingItemId)
    {
        var request = new WhatsAppSupplierReminderRequest
        {
            BookingItemId = bookingItemId
        };
        
        var result = await _whatsAppService.GenerateSupplierReminderLinkAsync(request);
        
        if (!result.Success)
        {
            return SwapResponse()
                .WithErrorToast(result.ErrorMessage ?? "Failed to generate WhatsApp link")
                .Build();
        }
        
        // Redirect to WhatsApp deep link (will open in new tab via target="_blank" in view)
        return Redirect(result.DeepLink!);
    }
    
    /// <summary>
    /// Generates a WhatsApp deep link for payment reminder and redirects to it.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> PaymentReminder(int bookingId, decimal amountDue, int? contactId = null)
    {
        var request = new WhatsAppPaymentReminderRequest
        {
            BookingId = bookingId,
            AmountDue = amountDue,
            ContactId = contactId
        };
        
        var result = await _whatsAppService.GeneratePaymentReminderLinkAsync(request);
        
        if (!result.Success)
        {
            return SwapResponse()
                .WithErrorToast(result.ErrorMessage ?? "Failed to generate WhatsApp link")
                .Build();
        }
        
        // Redirect to WhatsApp deep link (will open in new tab via target="_blank" in view)
        return Redirect(result.DeepLink!);
    }
}
