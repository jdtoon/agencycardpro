using Microsoft.AspNetCore.Mvc.Razor;
using AgencyCardPro.Modules.Auth;
using AgencyCardPro.Modules.Audit;
using AgencyCardPro.Modules.Bookings;
using AgencyCardPro.Modules.Branding;
using AgencyCardPro.Modules.Calendar;
using AgencyCardPro.Modules.Clients;
using AgencyCardPro.Modules.Dashboard;
using AgencyCardPro.Modules.Email;
using AgencyCardPro.Modules.Inventory;
using AgencyCardPro.Modules.Invoicing;
using AgencyCardPro.Modules.Onboarding;
using AgencyCardPro.Modules.Quotes;
using AgencyCardPro.Modules.RateCards;
using AgencyCardPro.Modules.Settings;
using AgencyCardPro.Modules.SupplierPayments;

namespace AgencyCardPro.Infrastructure;

/// <summary>
/// Unified view location expander for all modules.
/// Maps controller names to their module view folders, eliminating the need
/// for individual ViewLocationExpander classes in each module.
/// </summary>
public class ModuleViewLocationExpander : IViewLocationExpander
{
    /// <summary>
    /// Maps controller names to their module folder names.
    /// Key: Controller name (without "Controller" suffix)
    /// Value: Module folder name under /Modules/
    /// </summary>
    private static readonly Dictionary<string, ModuleViewConfig> ControllerModuleMap = BuildControllerModuleMap();

    private static Dictionary<string, ModuleViewConfig> BuildControllerModuleMap()
    {
        var map = new Dictionary<string, ModuleViewConfig>(StringComparer.OrdinalIgnoreCase);

        AddMappings(map, AuthModule.Manifest.ViewLocationMappings);
        AddMappings(map, AuditModule.Manifest.ViewLocationMappings);
        AddMappings(map, BrandingModule.Manifest.ViewLocationMappings);
        AddMappings(map, ClientsModule.Manifest.ViewLocationMappings);
        AddMappings(map, EmailModule.Manifest.ViewLocationMappings);
        AddMappings(map, InventoryModule.Manifest.ViewLocationMappings);
        AddMappings(map, QuotesModule.Manifest.ViewLocationMappings);
        AddMappings(map, RateCardsModule.Manifest.ViewLocationMappings);
        AddMappings(map, SettingsModule.Manifest.ViewLocationMappings);
        AddMappings(map, OnboardingModule.Manifest.ViewLocationMappings);
        AddMappings(map, DashboardModule.Manifest.ViewLocationMappings);
        AddMappings(map, BookingsModule.Manifest.ViewLocationMappings);
        AddMappings(map, InvoicingModule.Manifest.ViewLocationMappings);
        AddMappings(map, SupplierPaymentsModule.Manifest.ViewLocationMappings);
        AddMappings(map, CalendarModule.Manifest.ViewLocationMappings);

        return map;
    }

    private static void AddMappings(
        Dictionary<string, ModuleViewConfig> target,
        IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> source)
    {
        foreach (var (controllerName, mapping) in source)
        {
            target[controllerName] = new ModuleViewConfig(mapping.ModuleName, mapping.SubFolder);
        }
    }

    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values needed
    }

    public IEnumerable<string> ExpandViewLocations(
        ViewLocationExpanderContext context, 
        IEnumerable<string> viewLocations)
    {
        if (context.ControllerName != null && 
            ControllerModuleMap.TryGetValue(context.ControllerName, out var config))
        {
            var moduleLocations = config.SubFolder != null
                ? new[]
                {
                    $"/Modules/{config.ModuleName}/Views/{config.SubFolder}/{{0}}.cshtml",
                    $"/Modules/{config.ModuleName}/Views/Shared/{{0}}.cshtml"
                }
                : new[]
                {
                    $"/Modules/{config.ModuleName}/Views/{{0}}.cshtml",
                    $"/Modules/{config.ModuleName}/Views/Shared/{{0}}.cshtml"
                };

            return moduleLocations.Concat(viewLocations);
        }

        return viewLocations;
    }

    /// <summary>
    /// Configuration for a module's view locations.
    /// </summary>
    private record ModuleViewConfig(string ModuleName, string? SubFolder = null);
}

/// <summary>
/// Extension methods for registering the module view location expander.
/// </summary>
public static class ModuleViewLocationExtensions
{
    /// <summary>
    /// Configures Razor view engine to find views in all module folders.
    /// Call this once instead of calling each module's ConfigureXxxViews method.
    /// </summary>
    public static void AddModuleViewLocations(this RazorViewEngineOptions options)
    {
        options.ViewLocationExpanders.Add(new ModuleViewLocationExpander());
    }
}
