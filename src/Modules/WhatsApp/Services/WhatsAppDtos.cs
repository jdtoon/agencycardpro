namespace AgencyCardPro.Modules.WhatsApp.Services;

/// <summary>
/// Request to generate a WhatsApp deep link for a booking confirmation to client.
/// </summary>
public class WhatsAppBookingConfirmationRequest
{
    public int BookingId { get; set; }
    public int? ContactId { get; set; } // Optional: specific contact to send to
}

/// <summary>
/// Request to generate a WhatsApp deep link for a supplier reminder.
/// </summary>
public class WhatsAppSupplierReminderRequest
{
    public int BookingItemId { get; set; }
}

/// <summary>
/// Request to generate a WhatsApp deep link for a payment reminder.
/// </summary>
public class WhatsAppPaymentReminderRequest
{
    public int BookingId { get; set; }
    public decimal AmountDue { get; set; }
    public int? ContactId { get; set; } // Optional: specific contact to send to
}

/// <summary>
/// Result of generating a WhatsApp deep link.
/// </summary>
public class WhatsAppResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public string? DeepLink { get; set; }
    public string? PhoneNumber { get; set; }
    public string? MessagePreview { get; set; }
    
    public static WhatsAppResult Succeeded(string deepLink, string phoneNumber, string messagePreview) => new() 
    { 
        Success = true, 
        DeepLink = deepLink,
        PhoneNumber = phoneNumber,
        MessagePreview = messagePreview
    };
    
    public static WhatsAppResult Failed(string error) => new() 
    { 
        Success = false, 
        ErrorMessage = error 
    };
}
