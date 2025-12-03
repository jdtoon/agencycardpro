using WebOptimizer;

namespace AgencyCardPro.Infrastructure;

/// <summary>
/// Extension methods for configuring WebOptimizer CSS/JS bundling.
/// </summary>
public static class WebOptimizerExtensions
{
    /// <summary>
    /// Configures CSS and JavaScript bundling and minification.
    /// </summary>
    public static IServiceCollection AddWebOptimizerConfig(this IServiceCollection services, IWebHostEnvironment environment)
    {
        services.AddWebOptimizer(pipeline =>
        {
            // Main app CSS bundle (used in _Layout.cshtml)
            pipeline.AddCssBundle("/css/bundle.css",
                "css/base.css",
                "css/layout.css",
                "css/components.css",
                "css/forms.css",
                "css/quote-builder.css",
                "css/responsive.css",
                "css/shortcuts.css",
                "css/dashboard.css",
                "css/users.css",
                "css/branding.css",
                "css/audit.css",
                "css/clients.css",
                "css/email.css",
                "css/ratecards.css",
                "css/backup.css",
                "css/template-designer.css"
            ).MinifyCss();

            // Main app JS bundle (used in _Layout.cshtml)
            pipeline.AddJavaScriptBundle("/js/bundle.js",
                "js/layout.js",
                "js/rate-cards.js",
                "js/settings.js",
                "js/quote-builder.js",
                "js/branding.js",
                "js/clients.js",
                "js/email.js",
                "js/ratecards-import.js",
                "js/audit.js",
                "js/template-designer.js"
            ).MinifyJavaScript();

            // Auth-only CSS bundle (used in _AuthLayout.cshtml)
            // Lightweight: only base styles + auth-specific styles
            pipeline.AddCssBundle("/css/auth-bundle.css",
                "css/base.css",
                "css/forms.css",
                "css/auth.css"
            ).MinifyCss();

            // Auth-only JS bundle (used in _AuthLayout.cshtml)
            pipeline.AddJavaScriptBundle("/js/auth-bundle.js",
                "js/auth.js"
            ).MinifyJavaScript();
        },
        options =>
        {
            // IMPORTANT: Always bundle (don't unbundle into individual files)
            // This prevents relative path issues when on /Account/Login etc.
            options.EnableTagHelperBundling = true;
            
            if (environment.IsDevelopment())
            {
                // Disable caching for easier debugging (changes reflect immediately)
                options.EnableCaching = false;
                options.EnableMemoryCache = false;
                options.EnableDiskCache = false;
            }
            else
            {
                // Production: enable caching for performance
                options.EnableCaching = true;
                options.EnableMemoryCache = true;
                // Disable disk cache in Docker to avoid stale cache issues
                options.EnableDiskCache = false;
            }
        });

        return services;
    }
}
