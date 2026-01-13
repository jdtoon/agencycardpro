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
        
        // Contact events (Phase 2C) - refresh contacts list when contacts change
        events.When(ClientEvents.Contact.Created)
            .RefreshPartialAsync(ClientElements.ClientContacts, ClientViews.Partials.ClientContacts, async ctx =>
            {
                var clientId = GetClientId(ctx);
                if (clientId == null) return null;

                var service = ctx.RequestServices.GetRequiredService<IClientContactService>();
                var contacts = await service.GetForClientAsync(clientId.Value);
                ctx.Items["ClientId"] = clientId.Value;
                return contacts;
            });
        
        events.When(ClientEvents.Contact.Updated)
            .RefreshPartialAsync(ClientElements.ClientContacts, ClientViews.Partials.ClientContacts, async ctx =>
            {
                var clientId = GetClientId(ctx);
                if (clientId == null) return null;

                var service = ctx.RequestServices.GetRequiredService<IClientContactService>();
                var contacts = await service.GetForClientAsync(clientId.Value);
                ctx.Items["ClientId"] = clientId.Value;
                return contacts;
            });
        
        events.When(ClientEvents.Contact.Deleted)
            .RefreshPartialAsync(ClientElements.ClientContacts, ClientViews.Partials.ClientContacts, async ctx =>
            {
                var clientId = GetClientId(ctx);
                if (clientId == null) return null;

                var service = ctx.RequestServices.GetRequiredService<IClientContactService>();
                var contacts = await service.GetForClientAsync(clientId.Value);
                ctx.Items["ClientId"] = clientId.Value;
                return contacts;
            });
    }
    
    private static int? GetClientId(HttpContext ctx)
    {
        if (ctx.Items.TryGetValue("clientId", out var itemId))
        {
            if (itemId is int id) return id;
            if (int.TryParse(itemId?.ToString(), out var parsedId)) return parsedId;
        }

        if (ctx.Request.HasFormContentType)
        {
            var form = ctx.Request.Form;
            if (form.TryGetValue("clientId", out var formClientId) &&
                int.TryParse(formClientId.ToString(), out var parsedFormClientId))
            {
                return parsedFormClientId;
            }
        }

        if (ctx.Request.Query.TryGetValue("clientId", out var queryClientId))
        {
            if (int.TryParse(queryClientId.ToString(), out var parsedQueryClientId)) 
                return parsedQueryClientId;
        }

        return null;
    }
}
