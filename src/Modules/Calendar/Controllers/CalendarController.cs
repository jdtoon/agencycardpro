using AgencyCardPro.Data;
using AgencyCardPro.Modules.Calendar.Services;
using AgencyCardPro.Modules.Calendar.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Calendar.Controllers;

[Authorize]
public class CalendarController : Controller
{
    private readonly IOperationsCalendarService _calendarService;
    private readonly IOperationsCalendarExportService _exportService;
    private readonly AppDbContext _db;

    public CalendarController(
        IOperationsCalendarService calendarService, 
        IOperationsCalendarExportService exportService,
        AppDbContext db)
    {
        _calendarService = calendarService;
        _exportService = exportService;
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return this.SwapView(CalendarViews.Pages.Index);
    }

    [HttpGet]
    public async Task<IActionResult> Day(string? date)
    {
        DateOnly targetDate;
        if (string.IsNullOrEmpty(date) || !DateOnly.TryParse(date, out targetDate))
        {
            targetDate = DateOnly.FromDateTime(DateTime.Today);
        }
        
        var dayData = await _calendarService.GetDayAsync(targetDate);
        
        return this.SwapView(CalendarViews.Partials.DayView, dayData);
    }

    [HttpGet]
    public async Task<IActionResult> DayContent(string? date)
    {
        DateOnly targetDate;
        if (string.IsNullOrEmpty(date) || !DateOnly.TryParse(date, out targetDate))
        {
            targetDate = DateOnly.FromDateTime(DateTime.Today);
        }
        
        var dayData = await _calendarService.GetDayAsync(targetDate);
        
        return this.SwapView(CalendarViews.Partials.CalendarContent, dayData);
    }

    [HttpGet]
    public async Task<IActionResult> List(string? start, string? end)
    {
        DateOnly startDate;
        DateOnly endDate;
        
        if (string.IsNullOrEmpty(start) || !DateOnly.TryParse(start, out startDate))
        {
            startDate = DateOnly.FromDateTime(DateTime.Today);
        }
        
        if (string.IsNullOrEmpty(end) || !DateOnly.TryParse(end, out endDate))
        {
            endDate = startDate.AddDays(7);
        }
        
        var rangeData = await _calendarService.GetRangeAsync(startDate, endDate);
        
        return this.SwapView(CalendarViews.Partials.ListView, rangeData);
    }

    [HttpGet]
    public async Task<IActionResult> ItemQuickView(int itemId)
    {
        var item = await _db.BookingItems
            .Include(i => i.Booking)
                .ThenInclude(b => b!.Client)
            .Include(i => i.Supplier)
            .Where(i => i.Id == itemId)
            .Select(i => new OperationItemDto(
                i.Id,
                i.BookingId,
                i.Booking!.BookingRef,
                i.ServiceType.ToString(),
                i.ServiceName,
                i.ServiceDate ?? DateOnly.FromDateTime(DateTime.Today),
                i.EndDate,
                i.Nights,
                i.Booking!.Client!.Id,
                i.Booking!.Client!.Name,
                i.Supplier != null ? i.Supplier.Name : null,
                i.SupplierStatus.ToString(),
                i.Pax,
                i.Description,
                i.SupplierReference,
                i.SupplierNotes,
                i.CostPrice,
                i.SellingPrice,
                i.CostCurrencyCode,
                i.VoucherGenerated,
                i.VoucherSent,
                i.VoucherNumber,
                i.PaidToSupplier
            ))
            .FirstOrDefaultAsync();

        if (item == null)
        {
            return NotFound();
        }

        return PartialView("_ItemQuickViewModal", item);
    }

    [HttpGet]
    public async Task<IActionResult> Week(string? date)
    {
        DateOnly targetDate;
        if (string.IsNullOrEmpty(date) || !DateOnly.TryParse(date, out targetDate))
        {
            targetDate = DateOnly.FromDateTime(DateTime.Today);
        }

        // Calculate start of week (Sunday)
        var dayOfWeek = (int)targetDate.DayOfWeek;
        var startOfWeek = targetDate.AddDays(-dayOfWeek);
        var endOfWeek = startOfWeek.AddDays(6);

        var weekData = await _calendarService.GetRangeAsync(startOfWeek, endOfWeek);

        return PartialView("_WeekView", weekData);
    }

    [HttpGet]
    public async Task<IActionResult> Month(string? date)
    {
        DateOnly targetDate;
        if (string.IsNullOrEmpty(date) || !DateOnly.TryParse(date, out targetDate))
        {
            targetDate = DateOnly.FromDateTime(DateTime.Today);
        }

        // Calculate start of month (1st day)
        var startOfMonth = new DateOnly(targetDate.Year, targetDate.Month, 1);
        
        // Calculate grid start (may include days from previous month)
        var dayOfWeek = (int)startOfMonth.DayOfWeek;
        var gridStart = startOfMonth.AddDays(-dayOfWeek);
        
        // Calculate grid end (42 days = 6 weeks to ensure full month coverage)
        var gridEnd = gridStart.AddDays(41);

        var monthData = await _calendarService.GetRangeAsync(gridStart, gridEnd);

        return PartialView("_MonthView", monthData);
    }

    #region Export Actions

    /// <summary>
    /// Exports a specific day's operations to iCalendar format.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportDay(string? date)
    {
        DateOnly targetDate = DateOnly.TryParse(date, out var d) ? d : DateOnly.FromDateTime(DateTime.Today);
        
        var icsContent = await _exportService.ExportDayToICalAsync(targetDate);
        var fileName = $"operations-{targetDate:yyyy-MM-dd}.ics";
        
        return File(System.Text.Encoding.UTF8.GetBytes(icsContent), "text/calendar", fileName);
    }

    /// <summary>
    /// Exports a week's operations to iCalendar format.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportWeek(string? date)
    {
        DateOnly targetDate = DateOnly.TryParse(date, out var d) ? d : DateOnly.FromDateTime(DateTime.Today);
        
        // Calculate week range (Sunday to Saturday)
        var dayOfWeek = (int)targetDate.DayOfWeek;
        var startOfWeek = targetDate.AddDays(-dayOfWeek);
        var endOfWeek = startOfWeek.AddDays(6);
        
        var icsContent = await _exportService.ExportRangeToICalAsync(startOfWeek, endOfWeek);
        var fileName = $"operations-week-{startOfWeek:yyyy-MM-dd}.ics";
        
        return File(System.Text.Encoding.UTF8.GetBytes(icsContent), "text/calendar", fileName);
    }

    /// <summary>
    /// Exports a month's operations to iCalendar format.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportMonth(string? date)
    {
        DateOnly targetDate = DateOnly.TryParse(date, out var d) ? d : DateOnly.FromDateTime(DateTime.Today);
        
        var year = targetDate.Year;
        var month = targetDate.Month;
        var startOfMonth = new DateOnly(year, month, 1);
        var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
        
        var icsContent = await _exportService.ExportRangeToICalAsync(startOfMonth, endOfMonth);
        var fileName = $"operations-{year:0000}-{month:00}.ics";
        
        return File(System.Text.Encoding.UTF8.GetBytes(icsContent), "text/calendar", fileName);
    }

    /// <summary>
    /// Exports a custom date range to iCalendar format.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportRange(string? start, string? end)
    {
        DateOnly startDate = DateOnly.TryParse(start, out var s) ? s : DateOnly.FromDateTime(DateTime.Today);
        DateOnly endDate = DateOnly.TryParse(end, out var e) ? e : startDate.AddDays(30);
        
        var icsContent = await _exportService.ExportRangeToICalAsync(startDate, endDate);
        var fileName = $"operations-{startDate:yyyy-MM-dd}-to-{endDate:yyyy-MM-dd}.ics";
        
        return File(System.Text.Encoding.UTF8.GetBytes(icsContent), "text/calendar", fileName);
    }

    /// <summary>
    /// Exports upcoming operations (next 30 days by default) to iCalendar format.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportUpcoming(int days = 30)
    {
        var icsContent = await _exportService.ExportUpcomingToICalAsync(days);
        var fileName = $"operations-upcoming-{days}days.ics";
        
        return File(System.Text.Encoding.UTF8.GetBytes(icsContent), "text/calendar", fileName);
    }

    #endregion
}
