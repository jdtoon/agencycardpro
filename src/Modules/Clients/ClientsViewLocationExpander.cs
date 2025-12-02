using Microsoft.AspNetCore.Mvc.Razor;

namespace AgencyCardPro.Modules.Clients;

/// <summary>
/// Expands view locations to include the Clients module's Views folder.
/// </summary>
public class ClientsViewLocationExpander : IViewLocationExpander
{
    public void PopulateValues(ViewLocationExpanderContext context)
    {
        // No values needed
    }

    public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
    {
        // Add module view locations for Client controller only
        if (context.ControllerName == "Client")
        {
            var moduleLocations = new[]
            {
                "/Modules/Clients/Views/{0}.cshtml",
                "/Modules/Clients/Views/Shared/{0}.cshtml"
            };

            return moduleLocations.Concat(viewLocations);
        }

        return viewLocations;
    }
}
