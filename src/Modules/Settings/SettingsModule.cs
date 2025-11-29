using AgencyCardPro.Modules.Settings.Services;
using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Settings;

/// <summary>
/// Module registration for Settings (Master Data) functionality.
/// Handles: Room Types, Meal Plans, Currencies, Destinations, Suppliers, Rate Categories.
/// </summary>
public static class SettingsModule
{
    /// <summary>
    /// Registers settings module services with the DI container.
    /// </summary>
    public static IServiceCollection AddSettingsModule(this IServiceCollection services)
    {
        services.AddScoped<ISettingsService, SettingsService>();
        return services;
    }
    
    /// <summary>
    /// Configures Razor view engine to find Settings module views.
    /// </summary>
    public static void ConfigureSettingsViews(RazorViewEngineOptions options)
    {
        options.ViewLocationExpanders.Add(new SettingsViewLocationExpander());
    }
}
