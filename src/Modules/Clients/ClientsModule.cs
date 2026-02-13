using AgencyCardPro.Modules.Clients.Events;
using AgencyCardPro.Modules.Clients.Services;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.Clients;

/// <summary>
/// Module registration for Clients functionality.
/// </summary>
public static class ClientsModule
{
    public static ModuleManifest Manifest => new(
        "Clients",
        (services, _, _) => services.AddClientsModule(),
        GetSwapEventConfigurations(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Client"] = ("Clients", null)
        };

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(ClientEventConfig) };

    /// <summary>
    /// Registers client module services with the DI container.
    /// </summary>
    public static IServiceCollection AddClientsModule(this IServiceCollection services)
    {
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IClientContactService, ClientContactService>();
        services.AddScoped<IPricingTierService, PricingTierService>();
        services.AddScoped<IClientStatementService, ClientStatementService>();
        return services;
    }
}
