using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Settings;

/// <summary>
/// Expands view locations to include the Settings module's Views folder.
/// </summary>
public class SettingsViewLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values needed
    }

    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Add module view locations for Settings controller
        if (context.ControllerName == "Settings")
        {
            var moduleLocations = new[]
            {
                "/Modules/Settings/Views/{0}.cshtml",
                "/Modules/Settings/Views/Shared/{0}.cshtml"
            };
            
            return moduleLocations.Concat(viewLocations);
        }
        
        // Add module view locations for Backup controller
        if (context.ControllerName == "Backup")
        {
            var moduleLocations = new[]
            {
                "/Modules/Settings/Views/Backup/{0}.cshtml",
                "/Modules/Settings/Views/Shared/{0}.cshtml"
            };
            
            return moduleLocations.Concat(viewLocations);
        }
        
        return viewLocations;
    }
}
