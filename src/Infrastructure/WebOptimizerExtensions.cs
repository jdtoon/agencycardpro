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
    public static IServiceCollection AddWebOptimizerConfig(this IServiceCollection services)
    {
        services.AddWebOptimizer(pipeline =>
        {
            // Bundle all CSS files into a single minified file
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
                "css/audit.css"
            ).MinifyCss();

            // Bundle all JS files into a single minified file
            pipeline.AddJavaScriptBundle("/js/bundle.js",
                "js/layout.js",
                "js/rate-cards.js",
                "js/settings.js",
                "js/quote-builder.js",
                "js/branding.js"
            ).MinifyJavaScript();

            // Separate auth CSS bundle (used only on auth pages)
            pipeline.AddCssBundle("/css/auth.css",
                "css/auth.css"
            ).MinifyCss();
        });

        return services;
    }
}
