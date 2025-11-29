using AgencyCardPro.Modules.Settings.Services;
using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Settings;

/// <summary>
/// Module registration for Settings (Master Data) functionality.
/// Handles: Room Types, Meal Plans, Currencies, Destinations, Suppliers, Rate Categories.
/// Also includes Agency Settings UI (though AgencySettings entity is in Branding module).
/// </summary>
public static class SettingsModule
{
    /// <summary>
    /// Registers settings module services with the DI container.
    /// </summary>
    public static IServiceCollection AddSettingsModule(this IServiceCollection services)
    {
        services.AddScoped<ISettingsService, SettingsService>();
        
        // Register view location expander for module views
        services.Configure<RazorViewEngineOptions>(options =>
        {
            options.ViewLocationExpanders.Add(new SettingsViewLocationExpander());
        });
        
        return services;
    }
}
