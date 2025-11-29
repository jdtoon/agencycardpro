using AgencyCardPro.Modules.Inventory.Services;
using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Inventory;

/// <summary>
/// Module registration for Inventory functionality.
/// Handles: Hotels, Flights, Excursions, Transfers, Visas, and other inventory items.
/// </summary>
public static class InventoryModule
{
    /// <summary>
    /// Registers inventory module services with the DI container.
    /// </summary>
    public static IServiceCollection AddInventoryModule(this IServiceCollection services)
    {
        services.AddScoped<IInventoryService, InventoryService>();
        return services;
    }
    
    /// <summary>
    /// Configures Razor view engine to find Inventory module views.
    /// </summary>
    public static void ConfigureInventoryViews(RazorViewEngineOptions options)
    {
        options.ViewLocationExpanders.Add(new InventoryViewLocationExpander());
    }
}
