using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Inventory;

/// <summary>
/// Expands view locations to include the Inventory module's Views folder.
/// </summary>
public class InventoryViewLocationExpander : IViewLocationExpander
{
    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Add our module's view location
        var moduleLocations = new[]
        {
            "Modules/Inventory/Views/{0}.cshtml"
        };
        
        return moduleLocations.Concat(viewLocations);
    }

    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values to populate
    }
}
