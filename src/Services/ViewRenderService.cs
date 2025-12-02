using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace AgencyCardPro.Services;

public class ViewRenderService
{
    private readonly IRazorViewEngine _viewEngine;
    private readonly ITempDataProvider _tempDataProvider;
    private readonly IServiceProvider _serviceProvider;

    public ViewRenderService(IRazorViewEngine viewEngine,
        ITempDataProvider tempDataProvider,
        IServiceProvider serviceProvider)
    {
        _viewEngine = viewEngine;
        _tempDataProvider = tempDataProvider;
        _serviceProvider = serviceProvider;
    }

    public async Task<string> RenderToStringAsync(string viewName, object model)
    {
        return await RenderToStringAsync(viewName, model, null);
    }

    public async Task<string> RenderToStringAsync(string viewName, object model, ViewDataDictionary? viewData)
    {
        var httpContext = new DefaultHttpContext { RequestServices = _serviceProvider };
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());

        using (var sw = new StringWriter())
        {
            var viewResult = _viewEngine.FindView(actionContext, viewName, false);

            if (viewResult.View == null)
            {
                // Try to find it as a path if it's not found by name
                viewResult = _viewEngine.GetView(null, viewName, false);
            }

            // Try module paths (e.g., "Quote/PdfTemplate" -> "Modules/Quotes/Views/PdfTemplate")
            if (viewResult.View == null && viewName.Contains('/'))
            {
                var parts = viewName.Split('/');
                if (parts.Length == 2)
                {
                    // First try with 's' suffix (Quote -> Quotes)
                    var modulePath = $"~/Modules/{parts[0]}s/Views/{parts[1]}.cshtml";
                    viewResult = _viewEngine.GetView(null, modulePath, false);
                    
                    // If not found, try without 's' suffix (Email -> Email)
                    if (viewResult.View == null)
                    {
                        modulePath = $"~/Modules/{parts[0]}/Views/{parts[1]}.cshtml";
                        viewResult = _viewEngine.GetView(null, modulePath, false);
                    }
                }
            }

            if (viewResult.View == null)
            {
                throw new ArgumentNullException($"{viewName} does not match any available view");
            }

            var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = model
            };
            
            // Copy ViewData values if provided
            if (viewData != null)
            {
                foreach (var kvp in viewData)
                {
                    viewDictionary[kvp.Key] = kvp.Value;
                }
            }

            var viewContext = new ViewContext(
                actionContext,
                viewResult.View,
                viewDictionary,
                new TempDataDictionary(actionContext.HttpContext, _tempDataProvider),
                sw,
                new HtmlHelperOptions()
            );

            await viewResult.View.RenderAsync(viewContext);
            return sw.ToString();
        }
    }
}
