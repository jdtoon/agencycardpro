namespace AgencyCardPro.Modules.Calendar.Services;

/// <summary>
/// Service for exporting operations calendar data to various calendar formats.
/// </summary>
public interface IOperationsCalendarExportService
{
    /// <summary>
    /// Exports operations for a specific day to iCalendar (.ics) format.
    /// </summary>
    Task<string> ExportDayToICalAsync(DateOnly date);

    /// <summary>
    /// Exports operations for a date range to iCalendar (.ics) format.
    /// </summary>
    Task<string> ExportRangeToICalAsync(DateOnly start, DateOnly end);

    /// <summary>
    /// Exports all upcoming operations for the next N days to iCalendar (.ics) format.
    /// </summary>
    Task<string> ExportUpcomingToICalAsync(int daysAhead = 30);
}
