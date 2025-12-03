using AgencyCardPro.Modules.Auth.Services;
using AgencyCardPro.Modules.Clients.Events;
using AgencyCardPro.Modules.Clients.Services;
using AgencyCardPro.Modules.Clients.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Clients.Controllers;

[Authorize]
public class ClientController : SwapController
{
    private readonly IClientService _clientService;
    private readonly IPermissionService _permissions;

    public ClientController(IClientService clientService, IPermissionService permissions)
    {
        _clientService = clientService;
        _permissions = permissions;
    }

    /// <summary>
    /// Client list page.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!_permissions.CanViewClients())
        {
            return RedirectToAction("AccessDenied", "Account");
        }

        var filter = new ClientFilterDto { Page = 1 };
        var result = await _clientService.GetPaginatedAsync(filter);
        var countries = await _clientService.GetCountriesAsync();

        ViewData["FilterModel"] = filter;
        ViewData["Countries"] = countries;

        return SwapView(result);
    }

    /// <summary>
    /// Search/filter clients (partial refresh).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] ClientFilterDto filter)
    {
        if (!_permissions.CanViewClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to view clients")
                .Build();
        }

        var result = await _clientService.GetPaginatedAsync(filter);
        ViewData["FilterModel"] = filter;
        return PartialView(ClientViews.Partials.ClientList, result);
    }

    /// <summary>
    /// Show create client modal.
    /// </summary>
    [HttpGet]
    public IActionResult Create()
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to create clients")
                .Build();
        }

        var model = new ClientFormDto();
        return PartialView(ClientViews.Partials.ClientModal, model);
    }

    /// <summary>
    /// Create a new client.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] ClientFormDto dto)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to create clients")
                .Build();
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return SwapResponse()
                .WithErrorToast("Client name is required")
                .Build();
        }

        // Check for duplicate email
        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            if (await _clientService.EmailExistsAsync(dto.Email))
            {
                return SwapResponse()
                    .WithWarningToast("A client with this email already exists")
                    .Build();
            }
        }

        var client = await _clientService.CreateAsync(dto);

        return SwapResponse()
            .WithTrigger(ClientEvents.Client.Created, new { client.Id })
            .WithCreatedToast("Client", client.Name)
            .Build();
    }

    /// <summary>
    /// Show edit client modal.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to edit clients")
                .Build();
        }

        var model = await _clientService.GetFormDataAsync(id);
        if (model == null)
        {
            return NotFound();
        }

        return PartialView(ClientViews.Partials.ClientModal, model);
    }

    /// <summary>
    /// Update an existing client.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Edit([FromForm] ClientFormDto dto)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to edit clients")
                .Build();
        }

        if (!dto.Id.HasValue)
        {
            return BadRequest();
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return SwapResponse()
                .WithErrorToast("Client name is required")
                .Build();
        }

        // Check for duplicate email
        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            if (await _clientService.EmailExistsAsync(dto.Email, dto.Id))
            {
                return SwapResponse()
                    .WithWarningToast("Another client with this email already exists")
                    .Build();
            }
        }

        var client = await _clientService.UpdateAsync(dto.Id.Value, dto);

        return SwapResponse()
            .WithTrigger(ClientEvents.Client.Updated, new { client.Id })
            .WithUpdatedToast("Client", client.Name)
            .Build();
    }

    /// <summary>
    /// Delete a client.
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to delete clients")
                .Build();
        }

        var client = await _clientService.GetByIdAsync(id);
        if (client == null)
        {
            return NotFound();
        }

        await _clientService.DeleteAsync(id);

        return SwapResponse()
            .WithTrigger(ClientEvents.Client.Deleted, new { id })
            .WithDeletedToast("Client", client.Name)
            .Build();
    }

    /// <summary>
    /// Show client details modal with quote history.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (!_permissions.CanViewClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to view client details")
                .Build();
        }

        var model = await _clientService.GetDetailsAsync(id);
        if (model == null)
        {
            return NotFound();
        }

        return PartialView(ClientViews.Partials.ClientDetails, model);
    }

    // === Quote Builder Integration ===

    /// <summary>
    /// Get clients for selector dropdown in Quote Builder.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SelectList([FromQuery] string? clientSearch)
    {
        var clients = await _clientService.GetForSelectAsync(clientSearch);
        return PartialView(ClientViews.Partials.ClientSelectList, clients);
    }

    /// <summary>
    /// Get client data for auto-fill in Quote Builder.
    /// Returns JSON for JavaScript consumption.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetClientData(int id)
    {
        var client = await _clientService.GetByIdAsync(id);
        if (client == null)
        {
            return NotFound();
        }

        return Json(new
        {
            id = client.Id,
            name = client.Name,
            email = client.Email,
            phone = client.Phone
        });
    }

    /// <summary>
    /// Show quick create modal from Quote Builder.
    /// </summary>
    [HttpGet]
    public IActionResult QuickCreate()
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to create clients")
                .Build();
        }

        return PartialView(ClientViews.Partials.QuickCreateModal, new ClientFormDto());
    }

    /// <summary>
    /// Quick create client from Quote Builder (returns data for auto-selection).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> QuickCreate([FromForm] ClientFormDto dto)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to create clients")
                .Build();
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return SwapResponse()
                .WithErrorToast("Client name is required")
                .Build();
        }

        var client = await _clientService.CreateAsync(dto);

        // Return empty response with HX-Trigger containing client data for auto-selection
        return SwapResponse()
            .WithSuccessToast("Client created successfully")
            .WithTrigger(ClientEvents.ClientCreated, new
            {
                id = client.Id,
                name = client.Name,
                email = client.Email ?? "",
                phone = client.Phone ?? ""
            })
            .Build();
    }
}
