using System.Text;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Calendar.Services;

/// <summary>
/// Service for exporting operations calendar data to iCalendar (.ics) format.
/// Follows RFC 5545 (iCalendar) specification.
/// </summary>
public class OperationsCalendarExportService : IOperationsCalendarExportService
{
    private readonly IOperationsCalendarService _calendarService;

    public OperationsCalendarExportService(IOperationsCalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    public async Task<string> ExportDayToICalAsync(DateOnly date)
    {
        var dayData = await _calendarService.GetDayAsync(date);
        return GenerateICalendar(dayData.Items, $"Operations - {date:yyyy-MM-dd}");
    }

    public async Task<string> ExportRangeToICalAsync(DateOnly start, DateOnly end)
    {
        var rangeData = await _calendarService.GetRangeAsync(start, end);
        return GenerateICalendar(rangeData.Items, $"Operations - {start:yyyy-MM-dd} to {end:yyyy-MM-dd}");
    }

    public async Task<string> ExportUpcomingToICalAsync(int daysAhead = 30)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var endDate = today.AddDays(daysAhead);
        var rangeData = await _calendarService.GetRangeAsync(today, endDate);
        return GenerateICalendar(rangeData.Items, $"Upcoming Operations - Next {daysAhead} days");
    }

    /// <summary>
    /// Generates an iCalendar (.ics) file from a list of operation items.
    /// Format follows RFC 5545 specification for maximum compatibility.
    /// </summary>
    private string GenerateICalendar(List<OperationItemDto> items, string calendarName)
    {
        var sb = new StringBuilder();
        
        // iCalendar header (RFC 5545)
        sb.AppendLine("BEGIN:VCALENDAR");
        sb.AppendLine("VERSION:2.0");
        sb.AppendLine("PRODID:-//AgencyCardPro//Operations Calendar//EN");
        sb.AppendLine("CALSCALE:GREGORIAN");
        sb.AppendLine("METHOD:PUBLISH");
        sb.AppendLine($"X-WR-CALNAME:{EscapeICalText(calendarName)}");
        sb.AppendLine("X-WR-CALDESC:Travel operations and bookings");
        sb.AppendLine("X-WR-TIMEZONE:UTC");

        // Generate events for each operation item
        foreach (var item in items)
        {
            sb.AppendLine(GenerateVEvent(item));
        }

        // iCalendar footer
        sb.AppendLine("END:VCALENDAR");

        return sb.ToString();
    }

    /// <summary>
    /// Generates a VEVENT entry for a single operation item.
    /// </summary>
    private string GenerateVEvent(OperationItemDto item)
    {
        var sb = new StringBuilder();
        
        sb.AppendLine("BEGIN:VEVENT");
        
        // Unique identifier (required by RFC 5545)
        sb.AppendLine($"UID:{item.BookingItemId}-{item.BookingId}@agencycardpro.com");
        
        // Creation timestamp (when this export was generated)
        sb.AppendLine($"DTSTAMP:{FormatICalDateTime(DateTime.UtcNow)}");
        
        // Event start date/time
        // For all-day events, use DATE format (YYYYMMDD) with VALUE=DATE
        sb.AppendLine($"DTSTART;VALUE=DATE:{FormatICalDate(item.ServiceDate)}");
        
        // Event end date/time
        // For multi-day services (hotels), use EndDate; otherwise single-day event
        if (item.EndDate.HasValue && item.EndDate.Value > item.ServiceDate)
        {
            // iCalendar end date is exclusive, so add 1 day
            var endDate = item.EndDate.Value.AddDays(1);
            sb.AppendLine($"DTEND;VALUE=DATE:{FormatICalDate(endDate)}");
        }
        else
        {
            // Single-day event - end date is next day (exclusive)
            var endDate = item.ServiceDate.AddDays(1);
            sb.AppendLine($"DTEND;VALUE=DATE:{FormatICalDate(endDate)}");
        }
        
        // Event summary (title) - shows in calendar grid
        var summary = $"{item.ServiceName} - {item.ClientName}";
        if (item.Nights.HasValue && item.Nights.Value > 0)
        {
            summary += $" ({item.Nights}N)";
        }
        sb.AppendLine($"SUMMARY:{EscapeICalText(summary)}");
        
        // Location (supplier name)
        if (!string.IsNullOrEmpty(item.SupplierName))
        {
            sb.AppendLine($"LOCATION:{EscapeICalText(item.SupplierName)}");
        }
        
        // Description with all relevant details
        var description = BuildEventDescription(item);
        sb.AppendLine($"DESCRIPTION:{EscapeICalText(description)}");
        
        // Categories/tags for filtering
        sb.AppendLine($"CATEGORIES:{item.ServiceType}");
        
        // Status indicator
        var status = item.SupplierStatus switch
        {
            "Confirmed" => "CONFIRMED",
            "Cancelled" => "CANCELLED",
            _ => "TENTATIVE"
        };
        sb.AppendLine($"STATUS:{status}");
        
        // Priority based on supplier status
        var priority = item.SupplierStatus == "Confirmed" ? "5" : "9"; // 1=highest, 9=lowest
        sb.AppendLine($"PRIORITY:{priority}");
        
        // Color suggestion (not standard but supported by some clients)
        var color = GetServiceColor(item.ServiceType);
        if (!string.IsNullOrEmpty(color))
        {
            sb.AppendLine($"COLOR:{color}");
        }
        
        // URL to view booking in system
        sb.AppendLine($"URL:https://app.agencycardpro.com/Bookings/Details/{item.BookingId}");
        
        sb.AppendLine("END:VEVENT");
        
        return sb.ToString();
    }

    /// <summary>
    /// Builds a comprehensive description text for the event.
    /// </summary>
    private string BuildEventDescription(OperationItemDto item)
    {
        var lines = new List<string>
        {
            $"Booking: {item.BookingRef}",
            $"Client: {item.ClientName}",
            $"Service: {item.ServiceType} - {item.ServiceName}",
            $"Pax: {item.Pax}"
        };

        if (!string.IsNullOrEmpty(item.SupplierName))
        {
            lines.Add($"Supplier: {item.SupplierName}");
        }

        lines.Add($"Status: {item.SupplierStatus}");

        if (item.Nights.HasValue && item.Nights.Value > 0)
        {
            lines.Add($"Nights: {item.Nights}");
            lines.Add($"Check-in: {item.ServiceDate:yyyy-MM-dd}");
            lines.Add($"Check-out: {item.EndDate:yyyy-MM-dd}");
        }
        else
        {
            lines.Add($"Date: {item.ServiceDate:yyyy-MM-dd}");
        }

        if (!string.IsNullOrEmpty(item.Description))
        {
            lines.Add($"Description: {item.Description}");
        }

        if (!string.IsNullOrEmpty(item.SupplierReference))
        {
            lines.Add($"Reference: {item.SupplierReference}");
        }

        // Pricing info
        lines.Add($"Cost: {item.CostPrice:F2} {item.CostCurrencyCode}");
        lines.Add($"Selling: {item.SellingPrice:F2} {item.CostCurrencyCode}");

        // Voucher status
        if (item.VoucherGenerated)
        {
            var voucherInfo = item.VoucherSent ? "Generated & Sent" : "Generated";
            if (!string.IsNullOrEmpty(item.VoucherNumber))
            {
                voucherInfo += $" ({item.VoucherNumber})";
            }
            lines.Add($"Voucher: {voucherInfo}");
        }

        // Payment status
        if (item.PaidToSupplier)
        {
            lines.Add("Payment: Paid to supplier");
        }

        if (!string.IsNullOrEmpty(item.SupplierNotes))
        {
            lines.Add($"Notes: {item.SupplierNotes}");
        }

        return string.Join("\\n", lines);
    }

    /// <summary>
    /// Formats a DateOnly as iCalendar DATE format (YYYYMMDD).
    /// </summary>
    private string FormatICalDate(DateOnly date)
    {
        return date.ToString("yyyyMMdd");
    }

    /// <summary>
    /// Formats a DateTime as iCalendar UTC DATETIME format (YYYYMMDDTHHmmssZ).
    /// </summary>
    private string FormatICalDateTime(DateTime dateTime)
    {
        return dateTime.ToUniversalTime().ToString("yyyyMMddTHHmmssZ");
    }

    /// <summary>
    /// Escapes special characters in iCalendar text fields according to RFC 5545.
    /// </summary>
    private string EscapeICalText(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        return text
            .Replace("\\", "\\\\")  // Backslash must be escaped first
            .Replace(";", "\\;")     // Semicolon
            .Replace(",", "\\,")     // Comma
            .Replace("\n", "\\n")    // Newline
            .Replace("\r", "");      // Remove carriage return
    }

    /// <summary>
    /// Gets a color code for service type (used by some calendar clients).
    /// </summary>
    private string? GetServiceColor(string serviceType)
    {
        return serviceType switch
        {
            "Hotel" => "blue",
            "Transfer" => "green",
            "Activity" => "orange",
            "Flight" => "purple",
            _ => null
        };
    }
}
