using Swap.Htmx;
using Microsoft.AspNetCore.Mvc;
using AgencyCardPro.Modules.Auth.Events;
using AgencyCardPro.Modules.Inventory.Events;
using AgencyCardPro.Modules.RateCards.Events;
using AgencyCardPro.Modules.Quotes.Events;
using AgencyCardPro.Modules.Settings.Events;
using AgencyCardPro.Modules.Branding;
using AgencyCardPro.Modules.Branding.Events;
using AgencyCardPro.Modules.Audit.Events;
using AgencyCardPro.Modules.Email.Events;
using AgencyCardPro.Modules.Clients.Events;
using AgencyCardPro.Modules.Bookings.Events;
using AgencyCardPro.Modules.WhatsApp.Events;

namespace AgencyCardPro.Infrastructure;

/// <summary>
/// Extension methods for configuring MVC and Swap.Htmx.
/// </summary>
public static class MvcExtensions
{
    /// <summary>
    /// Configures MVC controllers with views, model binders, branding, and module view locations.
    /// Uses session-based TempData to avoid cookie size issues with large imports.
    /// </summary>
    public static IServiceCollection AddMvcConfig(this IServiceCollection services)
    {
        services.AddControllersWithViews(options =>
        {
            // Accept both 123.45 and 123,45 for decimal inputs
            options.ModelBinderProviders.Insert(0, new InvariantDecimalModelBinderProvider());

            // CSRF protection - auto-validate anti-forgery tokens on POST/PUT/DELETE
            options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

            // === MODULE: Branding ===
            BrandingModule.ConfigureBrandingMvc(options);
        }).AddRazorOptions(options =>
        {
            // === MODULE: Views (unified expander for all modules) ===
            options.AddModuleViewLocations();
        }).AddSessionStateTempDataProvider(); // Use session instead of cookies for TempData

        return services;
    }

    /// <summary>
    /// Configures Swap.Htmx with all module event configurations.
    /// </summary>
    public static IServiceCollection AddSwapHtmxConfig(this IServiceCollection services)
    {
        services.AddSwapHtmx(options =>
        {
            options.AddConfig<AuthEventConfig>();
            options.AddConfig<InventoryEventConfig>();
            options.AddConfig<RateCardEventConfig>();
            options.AddConfig<QuoteEventConfig>();
            options.AddConfig<SettingsEventConfig>();
            options.AddConfig<BrandingEventConfig>();
            options.AddConfig<AuditEventConfig>();
            options.AddConfig<EmailEventConfig>();
            options.AddConfig<ClientEventConfig>();
            options.AddConfig<BookingEventConfig>();
            options.AddConfig<WhatsAppEventConfig>();
        });

        return services;
    }
}
