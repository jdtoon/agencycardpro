using AgencyCardPro.Modules.Inventory.Events;
using AgencyCardPro.Modules.Inventory.Services;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.Inventory;

/// <summary>
/// Module registration for Inventory functionality.
/// Handles: Hotels, Flights, Excursions, Transfers, Visas, and other inventory items.
/// </summary>
public static class InventoryModule
{
    public static ModuleManifest Manifest => new(
        "Inventory",
        (services, _, _) => services.AddInventoryModule(),
        GetSwapEventConfigurations(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Inventory"] = ("Inventory", null)
        };

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(InventoryEventConfig) };

    /// <summary>
    /// Registers inventory module services with the DI container.
    /// </summary>
    public static IServiceCollection AddInventoryModule(this IServiceCollection services)
    {
        services.AddScoped<IInventoryService, InventoryService>();
        return services;
    }
}
