using AgencyCardPro.Modules.Email.Events;
using AgencyCardPro.Modules.Email.Services;
using AgencyCardPro.Infrastructure;

namespace AgencyCardPro.Modules.Email;

/// <summary>
/// Module registration for Email functionality.
/// </summary>
public static class EmailModule
{
    public static ModuleManifest Manifest => new(
        "Email",
        (services, configuration, _) => services.AddEmailModule(configuration),
        GetSwapEventConfigurations(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Email"] = ("Email", null)
        };

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(EmailEventConfig) };

    /// <summary>
    /// Registers email module services with the DI container.
    /// </summary>
    public static IServiceCollection AddEmailModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure email settings
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        
        // Configure onboarding settings
        services.Configure<OnboardingSettings>(configuration.GetSection(OnboardingSettings.SectionName));
        
        // Register email services
        services.AddScoped<IEmailService, SesEmailService>();
        services.AddScoped<IOnboardingEmailService, OnboardingEmailService>();
        
        return services;
    }
}
