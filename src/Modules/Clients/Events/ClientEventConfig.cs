using AgencyCardPro.Modules.Clients.Services;
using AgencyCardPro.Modules.Clients.Views;
using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Clients.Events;

/// <summary>
/// Event configuration for Clients module.
/// Defines UI reactions to client events.
/// </summary>
public class ClientEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // When a client is created, refresh the client list
        events.When(ClientEvents.Client.Created)
            .RefreshPartialAsync(ClientElements.ClientList, ClientViews.Partials.ClientList, async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<IClientService>();
                return await service.GetPaginatedAsync(new ClientFilterDto { Page = 1 });
            });
        
        // When a client is updated, refresh the client list
        events.When(ClientEvents.Client.Updated)
            .RefreshPartialAsync(ClientElements.ClientList, ClientViews.Partials.ClientList, async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<IClientService>();
                return await service.GetPaginatedAsync(new ClientFilterDto { Page = 1 });
            });
        
        // When a client is deleted, refresh the client list
        events.When(ClientEvents.Client.Deleted)
            .RefreshPartialAsync(ClientElements.ClientList, ClientViews.Partials.ClientList, async ctx =>
            {
                var service = ctx.RequestServices.GetRequiredService<IClientService>();
                return await service.GetPaginatedAsync(new ClientFilterDto { Page = 1 });
            });
        
        // clientCreated event is handled by JavaScript in Quote Builder for auto-selection
        // Register it so the analyzer doesn't warn (no server-side action needed)
        events.When(ClientEvents.ClientCreated);
    }
}
