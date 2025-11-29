using AgencyCardPro.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Branding.Infrastructure;

/// <summary>
/// Filter that loads agency settings into ViewData for all views.
/// This allows the layout to access agency branding without passing it explicitly.
/// </summary>
public class AgencyBrandingFilter : IAsyncActionFilter
{
    private readonly AppDbContext _context;
    
    public AgencyBrandingFilter(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Load agency settings
        var settings = await _context.AgencySettings.AsNoTracking().FirstOrDefaultAsync();
        
        if (context.Controller is Controller controller)
        {
            controller.ViewData["AgencyName"] = settings?.AgencyName ?? "Travel Agency";
            controller.ViewData["AgencyLogoUrl"] = settings?.LogoUrl;
            controller.ViewData["AgencyPrimaryColor"] = settings?.PrimaryColor ?? "#10B981";
        }
        
        await next();
    }
}
