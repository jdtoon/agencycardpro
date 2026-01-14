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
    private readonly AppDbContext _db;

    public CalendarController(IOperationsCalendarService calendarService, AppDbContext db)
    {
        _calendarService = calendarService;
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
}
