using AgencyCardPro.Modules.Email.Services;

namespace AgencyCardPro.Modules.Email;

/// <summary>
/// Module registration for Email functionality.
/// </summary>
public static class EmailModule
{
    /// <summary>
    /// Registers email module services with the DI container.
    /// </summary>
    public static IServiceCollection AddEmailModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure email settings
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        
        // Register email service
        services.AddScoped<IEmailService, SesEmailService>();
        
        return services;
    }
}
