using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Inventory;

/// <summary>
/// Expands view locations to include the Inventory module's Views folder.
/// </summary>
public class InventoryViewLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values needed
    }

    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Add module view locations for Inventory controller
        if (context.ControllerName == "Inventory")
        {
            var moduleLocations = new[]
            {
                "/Modules/Inventory/Views/{0}.cshtml",
                "/Modules/Inventory/Views/Shared/{0}.cshtml"
            };
            
            return moduleLocations.Concat(viewLocations);
        }
        
        return viewLocations;
    }
}
