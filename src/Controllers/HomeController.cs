using AgencyCardPro.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly DashboardService _dashboardService;

    public HomeController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// Main dashboard page - just the shell, components load independently
    /// </summary>
    public IActionResult Index()
    {
        return this.SwapView();
    }

    /// <summary>
    /// Stats cards component (rate cards, quotes, inventory counts)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Stats()
    {
        var model = await _dashboardService.GetStatsAsync();
        return PartialView("_DashboardStats", model);
    }

    /// <summary>
    /// Alerts component (expired, expiring, draft rate cards)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Alerts()
    {
        var model = await _dashboardService.GetAlertsAsync();
        return PartialView("_DashboardAlerts", model);
    }

    /// <summary>
    /// Recent rate cards component
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> RecentRateCards()
    {
        var model = await _dashboardService.GetRecentRateCardsAsync();
        return PartialView("_RecentRateCards", model);
    }

    /// <summary>
    /// Recent quotes component
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> RecentQuotes()
    {
        var model = await _dashboardService.GetRecentQuotesAsync();
        return PartialView("_RecentQuotes", model);
    }

    /// <summary>
    /// Top hotels component
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> TopHotels()
    {
        var model = await _dashboardService.GetTopHotelsAsync();
        return PartialView("_TopHotels", model);
    }

    /// <summary>
    /// Inventory breakdown component
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> InventoryBreakdown()
    {
        var model = await _dashboardService.GetInventoryBreakdownAsync();
        return PartialView("_InventoryBreakdown", model);
    }

    /// <summary>
    /// Activity feed component - shows recent activity across all modules
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ActivityFeed()
    {
        var model = await _dashboardService.GetActivityFeedAsync();
        return PartialView("_ActivityFeed", model);
    }

    /// <summary>
    /// Client stats component
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ClientStats()
    {
        var model = await _dashboardService.GetClientStatsAsync();
        return PartialView("_ClientStats", model);
    }

    /// <summary>
    /// Email stats component
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> EmailStats()
    {
        var model = await _dashboardService.GetEmailStatsAsync();
        return PartialView("_EmailStats", model);
    }

    /// <summary>
    /// System health component (admin only)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SystemHealth()
    {
        // Only show to admins
        if (!User.IsInRole("Admin") && User.FindFirst("IsAdmin")?.Value != "true")
        {
            return Content("");
        }
        
        var model = await _dashboardService.GetSystemHealthAsync();
        return PartialView("_SystemHealth", model);
    }
}
