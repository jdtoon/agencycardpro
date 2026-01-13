using AgencyCardPro.Modules.Clients.Services;

namespace AgencyCardPro.Modules.Clients;

/// <summary>
/// Module registration for Clients functionality.
/// </summary>
public static class ClientsModule
{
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
