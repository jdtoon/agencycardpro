using System.Diagnostics;
using AgencyCardPro.Data;
using AgencyCardPro.Modules.Dashboard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Dashboard.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly DashboardService _dashboardService;
    private readonly AppDbContext _db;
    private readonly ILogger<HomeController> _logger;

    public HomeController(DashboardService dashboardService, AppDbContext db, ILogger<HomeController> logger)
    {
        _dashboardService = dashboardService;
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// Main dashboard page - just the shell, components load independently
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var onboardingComplete = await _db.SystemSettings.AnyAsync(s => s.Key == "OnboardingWizardCompleted");

        if (!onboardingComplete)
        {
            ViewData["ShowOnboardingResume"] = true;
            ViewData["OnboardingResumeStep"] = await GetOnboardingResumeStepAsync();
        }

        return this.SwapView();
    }

    private async Task<int> GetOnboardingResumeStepAsync()
    {
        // Step 1: agency settings
        var agency = await _db.AgencySettings.FirstOrDefaultAsync();
        if (agency == null || string.IsNullOrWhiteSpace(agency.AgencyName))
        {
            return 1;
        }

        // Steps 2-5: stored as SystemSettings IDs
        var keys = new[]
        {
            "OnboardingSupplierId",
            "OnboardingInventoryItemId",
            "OnboardingRateCardId",
            "OnboardingQuoteId"
        };

        var values = await _db.SystemSettings
            .Where(s => keys.Contains(s.Key))
            .Select(s => new { s.Key, s.Value })
            .ToListAsync();

        bool HasId(string k) => values.Any(v => v.Key == k && int.TryParse(v.Value, out var id) && id > 0);

        if (!HasId("OnboardingSupplierId")) return 2;
        if (!HasId("OnboardingInventoryItemId")) return 3;
        if (!HasId("OnboardingRateCardId")) return 4;
        if (!HasId("OnboardingQuoteId")) return 5;

        return 5;
    }

    /// <summary>
    /// Error page for unhandled exceptions.
    /// </summary>
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

        if (exceptionFeature?.Error != null)
        {
            _logger.LogError(exceptionFeature.Error, 
                "Unhandled exception on path {Path}. RequestId: {RequestId}", 
                exceptionFeature.Path, 
                requestId);
        }

        ViewData["RequestId"] = requestId;
        ViewData["ErrorMessage"] = "An unexpected error occurred. Our team has been notified.";
        
        return View();
    }

    /// <summary>
    /// Status code pages (404, 403, etc.)
    /// </summary>
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public new IActionResult StatusCode(int code)
    {
        ViewData["StatusCode"] = code;
        ViewData["Title"] = code switch
        {
            404 => "Page Not Found",
            403 => "Access Denied",
            500 => "Server Error",
            _ => "Error"
        };
        ViewData["Message"] = code switch
        {
            404 => "The page you're looking for doesn't exist or has been moved.",
            403 => "You don't have permission to access this resource.",
            500 => "Something went wrong on our end. Please try again later.",
            _ => "An error occurred while processing your request."
        };
        
        Response.StatusCode = code;
        return View();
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
