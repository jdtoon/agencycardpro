using AgencyCardPro.Modules.Inventory.Events;
using AgencyCardPro.Modules.Inventory.Services;

namespace AgencyCardPro.Modules.Inventory;

/// <summary>
/// Module registration for Inventory functionality.
/// Handles: Hotels, Flights, Excursions, Transfers, Visas, and other inventory items.
/// </summary>
public static class InventoryModule
{
    public static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Inventory"] = ("Inventory", null)
        };

    public static IReadOnlyList<Type> GetSwapEventConfigurations() =>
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
