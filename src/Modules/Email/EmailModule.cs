using AgencyCardPro.Modules.Email.Services;
using Microsoft.AspNetCore.Mvc.Razor;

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
    
    /// <summary>
    /// Configures Razor view engine to find Email module views.
    /// </summary>
    public static void ConfigureEmailViews(RazorViewEngineOptions options)
    {
        options.ViewLocationExpanders.Add(new EmailViewLocationExpander());
    }
}
