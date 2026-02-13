using AgencyCardPro.Modules.Settings.Events;
using AgencyCardPro.Modules.Settings.Services;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.Settings;

/// <summary>
/// Module registration for Settings (Master Data) functionality.
/// Handles: Room Types, Meal Plans, Currencies, Destinations, Suppliers, Rate Categories.
/// </summary>
public static class SettingsModule
{
    public static ModuleManifest Manifest => new(
        "Settings",
        (services, _, _) => services.AddSettingsModule(),
        GetSwapEventConfigurations(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Settings"] = ("Settings", null),
            ["PricingTiers"] = ("Settings", null),
            ["Backup"] = ("Settings", "Backup")
        };

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(SettingsEventConfig) };

    /// <summary>
    /// Registers settings module services with the DI container.
    /// </summary>
    public static IServiceCollection AddSettingsModule(this IServiceCollection services)
    {
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddHttpClient<ICurrencyService, CurrencyService>();
        services.AddHttpClient<ICountryService, CountryService>();
        services.AddScoped<IPricingService, PricingService>();
        return services;
    }
}
