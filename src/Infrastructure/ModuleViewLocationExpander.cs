using Microsoft.AspNetCore.Mvc.Razor;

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
    private static readonly Dictionary<string, ModuleViewConfig> ControllerModuleMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Account"] = new("Auth"),
        ["Audit"] = new("Audit"),
        ["Branding"] = new("Branding"),
        ["Client"] = new("Clients"),
        ["Email"] = new("Email"),
        ["Inventory"] = new("Inventory"),
        ["Quote"] = new("Quotes"),
        ["RateCard"] = new("RateCards"),
        ["Settings"] = new("Settings"),
        ["PricingTiers"] = new("Settings"),
        ["Backup"] = new("Settings", "Backup"),  // Sub-folder within Settings
        ["Onboarding"] = new("Onboarding"),
        ["Home"] = new("Dashboard"),
        ["Dashboard"] = new("Dashboard"),
        ["Booking"] = new("Bookings"),
        ["Invoice"] = new("Invoicing"),
        ["SupplierPayments"] = new("SupplierPayments"),
        ["Calendar"] = new("Calendar"),
    };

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
