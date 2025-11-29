using AgencyCardPro.Modules.Branding.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Branding;

/// <summary>
/// Module registration for Agency Branding functionality.
/// Handles agency settings, dynamic theming, and branding assets.
/// </summary>
public static class BrandingModule
{
    /// <summary>
    /// Registers branding module services with the DI container.
    /// </summary>
    public static IServiceCollection AddBrandingModule(this IServiceCollection services)
    {
        // No additional services needed for now
        // AgencyBrandingFilter is registered via ConfigureBrandingMvc
        return services;
    }
    
    /// <summary>
    /// Configures MVC options for the branding module.
    /// </summary>
    public static void ConfigureBrandingMvc(MvcOptions options)
    {
        // Add the branding filter globally
        options.Filters.Add<AgencyBrandingFilter>();
    }
    
    /// <summary>
    /// Configures Razor view engine to find Branding module views.
    /// </summary>
    public static void ConfigureBrandingViews(RazorViewEngineOptions options)
    {
        options.ViewLocationExpanders.Add(new BrandingViewLocationExpander());
    }
}
