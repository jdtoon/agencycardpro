using AgencyCardPro.Modules.WhatsApp.Events;
using AgencyCardPro.Modules.WhatsApp.Services;

namespace AgencyCardPro.Modules.WhatsApp;

/// <summary>
/// Module registration for WhatsApp functionality.
/// </summary>
public static class WhatsAppModule
{
    public static IReadOnlyList<Type> GetSwapEventConfigurations() =>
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
