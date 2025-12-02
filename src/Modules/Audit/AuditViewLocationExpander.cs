using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Audit;

/// <summary>
/// Expands view locations to include the Audit module's Views folder.
/// Only applies to the AuditController to avoid intercepting other controllers' views.
/// </summary>
public class AuditViewLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values needed
    }

    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Add module view locations for Audit controller only
        if (context.ControllerName == "Audit")
        {
            var moduleLocations = new[]
            {
                "/Modules/Audit/Views/{0}.cshtml",
                "/Modules/Audit/Views/Shared/{0}.cshtml"
            };
            
            return moduleLocations.Concat(viewLocations);
        }
        
        return viewLocations;
    }
}
