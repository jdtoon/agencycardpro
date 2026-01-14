using AgencyCardPro.Modules.Calendar.Services;
using AgencyCardPro.Modules.Calendar.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Calendar.Controllers;

[Authorize]
public class CalendarController : Controller
{
    private readonly IOperationsCalendarService _calendarService;

    public CalendarController(IOperationsCalendarService calendarService)
    {
        _calendarService = calendarService;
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
}
