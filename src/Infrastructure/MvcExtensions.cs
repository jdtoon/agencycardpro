using Swap.Htmx;
using Microsoft.AspNetCore.Mvc;
using AgencyCardPro.Modules.Auth;
using AgencyCardPro.Modules.Inventory;
using AgencyCardPro.Modules.RateCards;
using AgencyCardPro.Modules.Quotes;
using AgencyCardPro.Modules.Settings;
using AgencyCardPro.Modules.Branding;
using AgencyCardPro.Modules.Audit;
using AgencyCardPro.Modules.Email;
using AgencyCardPro.Modules.Clients;
using AgencyCardPro.Modules.Bookings;
using AgencyCardPro.Modules.WhatsApp;
using System.Reflection;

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
        var eventConfigs = AuthModule.GetSwapEventConfigurations()
            .Concat(InventoryModule.GetSwapEventConfigurations())
            .Concat(RateCardsModule.GetSwapEventConfigurations())
            .Concat(QuotesModule.GetSwapEventConfigurations())
            .Concat(SettingsModule.GetSwapEventConfigurations())
            .Concat(BrandingModule.GetSwapEventConfigurations())
            .Concat(AuditModule.GetSwapEventConfigurations())
            .Concat(EmailModule.GetSwapEventConfigurations())
            .Concat(ClientsModule.GetSwapEventConfigurations())
            .Concat(BookingsModule.GetSwapEventConfigurations())
            .Concat(WhatsAppModule.GetSwapEventConfigurations())
            .ToList();

        services.AddSwapHtmx((SwapHtmxOptions options) =>
        {
            foreach (var eventConfig in eventConfigs)
            {
                AddSwapEventConfig(options, eventConfig);
            }
        });

        return services;
    }

    private static void AddSwapEventConfig(object options, Type eventConfigType)
    {
        var addConfigMethod = options.GetType()
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .FirstOrDefault(m =>
                m.Name == "AddConfig" &&
                m.IsGenericMethodDefinition &&
                m.GetGenericArguments().Length == 1 &&
                m.GetParameters().Length == 0);

        if (addConfigMethod == null)
        {
            throw new InvalidOperationException("Swap.Htmx AddConfig<T>() method not found.");
        }

        addConfigMethod.MakeGenericMethod(eventConfigType).Invoke(options, null);
    }
}
