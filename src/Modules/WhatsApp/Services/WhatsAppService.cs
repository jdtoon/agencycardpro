using System.Text;
using System.Web;
using AgencyCardPro.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AgencyCardPro.Modules.WhatsApp.Services;

/// <summary>
/// Service for generating WhatsApp deep links with templated messages.
/// </summary>
public interface IWhatsAppService
{
    /// <summary>
    /// Generates a WhatsApp deep link for booking confirmation to client.
    /// </summary>
    Task<WhatsAppResult> GenerateBookingConfirmationLinkAsync(WhatsAppBookingConfirmationRequest request);
    
    /// <summary>
    /// Generates a WhatsApp deep link for supplier reminder/request.
    /// </summary>
    Task<WhatsAppResult> GenerateSupplierReminderLinkAsync(WhatsAppSupplierReminderRequest request);
    
    /// <summary>
    /// Generates a WhatsApp deep link for payment reminder to client.
    /// </summary>
    Task<WhatsAppResult> GeneratePaymentReminderLinkAsync(WhatsAppPaymentReminderRequest request);
}

/// <summary>
/// WhatsApp service implementation using deep links (no API credentials required).
/// </summary>
public class WhatsAppService : IWhatsAppService
{
    private readonly WhatsAppSettings _settings;
    private readonly AppDbContext _db;
    private readonly ILogger<WhatsAppService> _logger;
    
    public WhatsAppService(
        IOptions<WhatsAppSettings> settings,
        AppDbContext db,
        ILogger<WhatsAppService> logger)
    {
        _settings = settings.Value;
        _db = db;
        _logger = logger;
    }
    
    public async Task<WhatsAppResult> GenerateBookingConfirmationLinkAsync(WhatsAppBookingConfirmationRequest request)
    {
        // Load booking with client and contacts
        var booking = await _db.Set<Modules.Bookings.Entities.Booking>()
            .Include(b => b.Client)
                .ThenInclude(c => c!.Contacts)
            .FirstOrDefaultAsync(b => b.Id == request.BookingId);
        
        if (booking == null)
        {
            return WhatsAppResult.Failed("Booking not found");
        }
        
        if (booking.Client == null)
        {
            return WhatsAppResult.Failed("Booking has no client");
        }
        
        // Determine phone number
        string? phoneNumber = null;
        
        if (request.ContactId.HasValue)
        {
            // Use specific contact
            var contact = booking.Client.Contacts.FirstOrDefault(c => c.Id == request.ContactId.Value);
            phoneNumber = contact?.Phone;
        }
        else
        {
            // Try primary contact first, then any contact with phone, then client phone
            var primaryContact = booking.Client.Contacts.FirstOrDefault(c => c.IsPrimary);
            phoneNumber = primaryContact?.Phone 
                ?? booking.Client.Contacts.FirstOrDefault(c => !string.IsNullOrEmpty(c.Phone))?.Phone
                ?? booking.Client.Phone;
        }
        
        if (string.IsNullOrEmpty(phoneNumber))
        {
            return WhatsAppResult.Failed("No phone number found for client");
        }
        
        // Build message
        var message = BuildBookingConfirmationMessage(booking);
        
        // Generate deep link
        var deepLink = GenerateDeepLink(phoneNumber, message);
        
        _logger.LogInformation("Generated WhatsApp booking confirmation link for booking {BookingRef}", booking.BookingRef);
        
        return WhatsAppResult.Succeeded(deepLink, phoneNumber, message);
    }
    
    public async Task<WhatsAppResult> GenerateSupplierReminderLinkAsync(WhatsAppSupplierReminderRequest request)
    {
        // Load booking item with supplier and booking
        var bookingItem = await _db.Set<Modules.Bookings.Entities.BookingItem>()
            .Include(bi => bi.Supplier)
            .Include(bi => bi.Booking)
            .FirstOrDefaultAsync(bi => bi.Id == request.BookingItemId);
        
        if (bookingItem == null)
        {
            return WhatsAppResult.Failed("Booking item not found");
        }
        
        if (bookingItem.Supplier == null)
        {
            return WhatsAppResult.Failed("Booking item has no supplier");
        }
        
        var phoneNumber = bookingItem.Supplier.ContactPhone;
        
        if (string.IsNullOrEmpty(phoneNumber))
        {
            return WhatsAppResult.Failed("Supplier has no phone number");
        }
        
        // Build message
        var message = BuildSupplierReminderMessage(bookingItem);
        
        // Generate deep link
        var deepLink = GenerateDeepLink(phoneNumber, message);
        
        _logger.LogInformation("Generated WhatsApp supplier reminder link for booking item {BookingItemId}", bookingItem.Id);
        
        return WhatsAppResult.Succeeded(deepLink, phoneNumber, message);
    }
    
    public async Task<WhatsAppResult> GeneratePaymentReminderLinkAsync(WhatsAppPaymentReminderRequest request)
    {
        // Load booking with client and contacts
        var booking = await _db.Set<Modules.Bookings.Entities.Booking>()
            .Include(b => b.Client)
                .ThenInclude(c => c!.Contacts)
            .FirstOrDefaultAsync(b => b.Id == request.BookingId);
        
        if (booking == null)
        {
            return WhatsAppResult.Failed("Booking not found");
        }
        
        if (booking.Client == null)
        {
            return WhatsAppResult.Failed("Booking has no client");
        }
        
        // Determine phone number
        string? phoneNumber = null;
        
        if (request.ContactId.HasValue)
        {
            var contact = booking.Client.Contacts.FirstOrDefault(c => c.Id == request.ContactId.Value);
            phoneNumber = contact?.Phone;
        }
        else
        {
            // Try primary contact first, then any contact with phone, then client phone
            var primaryContact = booking.Client.Contacts.FirstOrDefault(c => c.IsPrimary);
            phoneNumber = primaryContact?.Phone 
                ?? booking.Client.Contacts.FirstOrDefault(c => !string.IsNullOrEmpty(c.Phone))?.Phone
                ?? booking.Client.Phone;
        }
        
        if (string.IsNullOrEmpty(phoneNumber))
        {
            return WhatsAppResult.Failed("No phone number found for client");
        }
        
        // Build message
        var message = BuildPaymentReminderMessage(booking, request.AmountDue);
        
        // Generate deep link
        var deepLink = GenerateDeepLink(phoneNumber, message);
        
        _logger.LogInformation("Generated WhatsApp payment reminder link for booking {BookingRef}", booking.BookingRef);
        
        return WhatsAppResult.Succeeded(deepLink, phoneNumber, message);
    }
    
    private string BuildBookingConfirmationMessage(Modules.Bookings.Entities.Booking booking)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Hello {booking.Client?.Name},");
        sb.AppendLine();
        sb.AppendLine($"Your booking {booking.BookingRef} has been confirmed!");
        sb.AppendLine();
        
        if (booking.TravelStartDate.HasValue)
        {
            sb.AppendLine($"📅 Travel Date: {booking.TravelStartDate:d MMM yyyy}");
        }
        
        if (booking.Pax > 0)
        {
            sb.AppendLine($"👥 Passengers: {booking.Pax}");
        }
        
        if (!string.IsNullOrEmpty(booking.LeadGuestName))
        {
            sb.AppendLine($"Lead Guest: {booking.LeadGuestName}");
        }
        
        sb.AppendLine();
        sb.AppendLine("We'll send you your detailed vouchers shortly. Have a wonderful trip!");
        
        return sb.ToString();
    }
    
    private string BuildSupplierReminderMessage(Modules.Bookings.Entities.BookingItem bookingItem)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Hello {bookingItem.Supplier?.Name},");
        sb.AppendLine();
        sb.AppendLine($"Booking Request: {bookingItem.Booking?.BookingRef}");
        sb.AppendLine($"Service: {bookingItem.ServiceName}");
        
        if (bookingItem.ServiceDate.HasValue)
        {
            sb.AppendLine($"📅 Date: {bookingItem.ServiceDate:d MMM yyyy}");
        }
        
        if (bookingItem.Pax > 0)
        {
            sb.AppendLine($"👥 Pax: {bookingItem.Pax}");
        }
        
        if (bookingItem.Nights.HasValue)
        {
            sb.AppendLine($"🌙 Nights: {bookingItem.Nights}");
        }
        
        sb.AppendLine();
        sb.AppendLine("Please confirm availability and send confirmation.");
        
        if (!string.IsNullOrEmpty(bookingItem.Description))
        {
            sb.AppendLine();
            sb.AppendLine($"Notes: {bookingItem.Description}");
        }
        
        return sb.ToString();
    }
    
    private string BuildPaymentReminderMessage(Modules.Bookings.Entities.Booking booking, decimal amountDue)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Hello {booking.Client?.Name},");
        sb.AppendLine();
        sb.AppendLine($"Payment Reminder for Booking: {booking.BookingRef}");
        sb.AppendLine();
        sb.AppendLine($"💰 Amount Due: {amountDue:N2} {booking.SellingCurrencyCode}");
        
        if (booking.TravelStartDate.HasValue)
        {
            sb.AppendLine($"📅 Travel Date: {booking.TravelStartDate:d MMM yyyy}");
        }
        
        sb.AppendLine();
        sb.AppendLine("Please arrange payment at your earliest convenience.");
        sb.AppendLine();
        sb.AppendLine("Thank you!");
        
        return sb.ToString();
    }
    
    private string GenerateDeepLink(string phoneNumber, string message)
    {
        // Clean phone number (remove spaces, hyphens, parentheses)
        var cleanPhone = new string(phoneNumber.Where(c => char.IsDigit(c) || c == '+').ToArray());
        
        // Remove leading + if present (will be added back by wa.me)
        if (cleanPhone.StartsWith("+"))
        {
            cleanPhone = cleanPhone.Substring(1);
        }
        
        // Add default country code if needed and configured
        if (!string.IsNullOrEmpty(_settings.DefaultCountryCode) && !cleanPhone.StartsWith(_settings.DefaultCountryCode))
        {
            cleanPhone = _settings.DefaultCountryCode + cleanPhone;
        }
        
        // URL encode the message
        var encodedMessage = HttpUtility.UrlEncode(message);
        
        // Generate link based on settings
        if (_settings.UseWebLinks)
        {
            return $"https://web.whatsapp.com/send?phone={cleanPhone}&text={encodedMessage}";
        }
        else
        {
            return $"https://wa.me/{cleanPhone}?text={encodedMessage}";
        }
    }
}
