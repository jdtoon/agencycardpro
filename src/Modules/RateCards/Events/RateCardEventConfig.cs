using AgencyCardPro.Modules.RateCards.Services;
using AgencyCardPro.Modules.RateCards.Views;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.RateCards.Events;

public class RateCardEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        events.When(RateCardEvents.Ratecard.Created)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card created successfully");

        events.When(RateCardEvents.Ratecard.Updated)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .RefreshPartialAsync(RateCardElements.HeaderActions, RateCardViews.Partials.HeaderActions,
                  async ctx =>
                  {
                      // Get rateCardId from route data or Items
                      var rateCardId = GetRateCardId(ctx);
                      if (rateCardId == null) return null;
                      
                      var service = ctx.RequestServices.GetRequiredService<IRateCardService>();
                      return await service.GetByIdAsync(rateCardId.Value);
                  })
              .RefreshPartialAsync(RateCardElements.StatusBadge, RateCardViews.Partials.StatusBadge,
                  async ctx =>
                  {
                      var rateCardId = GetRateCardId(ctx);
                      if (rateCardId == null) return null;
                      
                      var service = ctx.RequestServices.GetRequiredService<IRateCardService>();
                      return await service.GetByIdAsync(rateCardId.Value);
                  })
              .SuccessToast("Rate card updated");

        events.When(RateCardEvents.Ratecard.Deleted)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .SuccessToast("Rate card deleted");

        events.When(RateCardEvents.Ratecard.Activated)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .RefreshPartialAsync(RateCardElements.HeaderActions, RateCardViews.Partials.HeaderActions,
                  async ctx =>
                  {
                      var rateCardId = GetRateCardId(ctx);
                      if (rateCardId == null) return null;
                      
                      var service = ctx.RequestServices.GetRequiredService<IRateCardService>();
                      return await service.GetByIdAsync(rateCardId.Value);
                  })
              .RefreshPartialAsync(RateCardElements.StatusBadge, RateCardViews.Partials.StatusBadge,
                  async ctx =>
                  {
                      var rateCardId = GetRateCardId(ctx);
                      if (rateCardId == null) return null;
                      
                      var service = ctx.RequestServices.GetRequiredService<IRateCardService>();
                      return await service.GetByIdAsync(rateCardId.Value);
                  })
              .SuccessToast("Rate card activated");

        events.When(RateCardEvents.Ratecard.Archived)
              .AlsoTrigger(RateCardEvents.Ratecard.Data.Changed)
              .RefreshPartialAsync(RateCardElements.HeaderActions, RateCardViews.Partials.HeaderActions,
                  async ctx =>
                  {
                      var rateCardId = GetRateCardId(ctx);
                      if (rateCardId == null) return null;
                      
                      var service = ctx.RequestServices.GetRequiredService<IRateCardService>();
                      return await service.GetByIdAsync(rateCardId.Value);
                  })
              .RefreshPartialAsync(RateCardElements.StatusBadge, RateCardViews.Partials.StatusBadge,
                  async ctx =>
                  {
                      var rateCardId = GetRateCardId(ctx);
                      if (rateCardId == null) return null;
                      
                      var service = ctx.RequestServices.GetRequiredService<IRateCardService>();
                      return await service.GetByIdAsync(rateCardId.Value);
                  })
              .SuccessToast("Rate card archived");

        events.When(RateCardEvents.Ratecard.Season.Added)
              .SuccessToast("Season created successfully");

        events.When(RateCardEvents.Ratecard.Season.Updated)
              .SuccessToast("Season updated");

        events.When(RateCardEvents.Ratecard.Season.Deleted)
              .SuccessToast("Season deleted");

        // Rate changes don't show toast - too frequent
        events.When(RateCardEvents.Ratecard.Rate.Changed);
    }
    
    private static int? GetRateCardId(HttpContext ctx)
    {
        // Try to get from route values
        if (ctx.Request.RouteValues.TryGetValue("id", out var routeId))
        {
            if (routeId is int id) return id;
            if (int.TryParse(routeId?.ToString(), out var parsedId)) return parsedId;
        }
        
        // Try to get from Items (set by controller)
        if (ctx.Items.TryGetValue("rateCardId", out var itemId))
        {
            if (itemId is int id) return id;
            if (int.TryParse(itemId?.ToString(), out var parsedId)) return parsedId;
        }
        
        return null;
    }
}
