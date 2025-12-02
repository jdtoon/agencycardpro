using AgencyCardPro.Modules.Clients.Services;
using Microsoft.AspNetCore.Mvc.Razor;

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
        return services;
    }

    /// <summary>
    /// Configures Razor view engine to find Clients module views.
    /// </summary>
    public static void ConfigureClientsViews(RazorViewEngineOptions options)
    {
        options.ViewLocationExpanders.Add(new ClientsViewLocationExpander());
    }
}
