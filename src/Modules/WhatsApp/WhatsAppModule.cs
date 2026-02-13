using AgencyCardPro.Modules.WhatsApp.Events;
using AgencyCardPro.Modules.WhatsApp.Services;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.WhatsApp;

/// <summary>
/// Module registration for WhatsApp functionality.
/// </summary>
public static class WhatsAppModule
{
    public static ModuleManifest Manifest => new(
        "WhatsApp",
        (services, configuration, _) => services.AddWhatsAppModule(configuration),
        GetSwapEventConfigurations(),
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase));

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(WhatsAppEventConfig) };

    /// <summary>
    /// Registers WhatsApp module services with the DI container.
    /// </summary>
    public static IServiceCollection AddWhatsAppModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure WhatsApp settings
        services.Configure<WhatsAppSettings>(configuration.GetSection(WhatsAppSettings.SectionName));
        
        // Register WhatsApp service
        services.AddScoped<IWhatsAppService, WhatsAppService>();
        
        return services;
    }
}
