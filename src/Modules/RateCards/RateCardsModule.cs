using AgencyCardPro.Modules.RateCards.Services;
using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.RateCards;

/// <summary>
/// Module registration for RateCards functionality.
/// Handles: Rate cards, seasons, room rates, pricing for inventory items.
/// </summary>
public static class RateCardsModule
{
    /// <summary>
    /// Registers RateCards module services with the DI container.
    /// </summary>
    public static IServiceCollection AddRateCardsModule(this IServiceCollection services)
    {
        services.AddScoped<IRateCardService, RateCardService>();
        services.AddScoped<IRateCardExportService, RateCardExportService>();
        return services;
    }
    
    /// <summary>
    /// Configures Razor view engine to find RateCards module views.
    /// </summary>
    public static void ConfigureRateCardsViews(RazorViewEngineOptions options)
    {
        options.ViewLocationExpanders.Add(new RateCardsViewLocationExpander());
    }
}
