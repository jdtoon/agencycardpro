using AgencyCardPro.Modules.QuoteTemplates.Services;
using AgencyCardPro.Modules.QuoteTemplates.Views;
using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.QuoteTemplates.Events;

/// <summary>
/// Event configuration for QuoteTemplates module.
/// Defines UI reactions to template events.
/// </summary>
public class QuoteTemplateEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // When a template is created, refresh the template list
        events.When(QuoteTemplateEvents.Template.Created)
            .RefreshPartialAsync(QuoteTemplateElements.TemplateList, QuoteTemplateViews.Partials.TemplateList, async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<IQuoteTemplateService>();
                return await service.GetTemplatesAsync();
            });
        
        // When a template is updated, refresh the template list
        events.When(QuoteTemplateEvents.Template.Updated)
            .RefreshPartialAsync(QuoteTemplateElements.TemplateList, QuoteTemplateViews.Partials.TemplateList, async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<IQuoteTemplateService>();
                return await service.GetTemplatesAsync();
            });
        
        // When a template is deleted, refresh the template list
        events.When(QuoteTemplateEvents.Template.Deleted)
            .RefreshPartialAsync(QuoteTemplateElements.TemplateList, QuoteTemplateViews.Partials.TemplateList, async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<IQuoteTemplateService>();
                return await service.GetTemplatesAsync();
            });
        
        // When a template is duplicated, refresh the template list
        events.When(QuoteTemplateEvents.Template.Duplicated)
            .RefreshPartialAsync(QuoteTemplateElements.TemplateList, QuoteTemplateViews.Partials.TemplateList, async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<IQuoteTemplateService>();
                return await service.GetTemplatesAsync();
            });
        
        // When a template active status is toggled, refresh the template list
        events.When(QuoteTemplateEvents.Template.Toggled)
            .RefreshPartialAsync(QuoteTemplateElements.TemplateList, QuoteTemplateViews.Partials.TemplateList, async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<IQuoteTemplateService>();
                return await service.GetTemplatesAsync();
            });
    }
}
