using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Audit;

/// <summary>
/// Expands view locations to include the Audit module's Views folder.
/// </summary>
public class AuditViewLocationExpander : IViewLocationExpander
{
    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        var moduleLocations = new[]
        {
            "Modules/Audit/Views/{0}.cshtml"
        };
        
        return moduleLocations.Concat(viewLocations);
    }

    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values to populate
    }
}
