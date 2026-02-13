using AgencyCardPro.Modules.Branding.Events;
using AgencyCardPro.Modules.Branding.Infrastructure;
using AgencyCardPro.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace AgencyCardPro.Modules.Branding;

/// <summary>
/// Module registration for Agency Branding functionality.
/// Handles agency settings, dynamic theming, and branding assets.
/// </summary>
public static class BrandingModule
{
    public static ModuleManifest Manifest => new(
        "Branding",
        (services, _, _) => services.AddBrandingModule(),
        GetSwapEventConfigurations(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Branding"] = ("Branding", null)
        };

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(BrandingEventConfig) };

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
}
