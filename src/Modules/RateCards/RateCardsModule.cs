using AgencyCardPro.Modules.RateCards.Events;
using AgencyCardPro.Modules.RateCards.Services;

namespace AgencyCardPro.Modules.RateCards;

/// <summary>
/// Module registration for RateCards functionality.
/// Handles: Rate cards, seasons, room rates, pricing for inventory items.
/// </summary>
public static class RateCardsModule
{
    public static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["RateCard"] = ("RateCards", null)
        };

    public static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(RateCardEventConfig) };

    /// <summary>
    /// Registers RateCards module services with the DI container.
    /// </summary>
    public static IServiceCollection AddRateCardsModule(this IServiceCollection services)
    {
        services.AddScoped<IRateCardService, RateCardService>();
        services.AddScoped<IRateCardExportService, RateCardExportService>();
        services.AddScoped<IRateCardTemplateService, RateCardTemplateService>();
        return services;
    }
}
