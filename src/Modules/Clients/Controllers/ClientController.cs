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
    private readonly IClientContactService _contactService;
    private readonly IPricingTierService _pricingTierService;
    private readonly IClientStatementService _statementService;
    private readonly IPermissionService _permissions;

    public ClientController(
        IClientService clientService,
        IClientContactService contactService,
        IPricingTierService pricingTierService,
        IClientStatementService statementService,
        IPermissionService permissions)
    {
        _clientService = clientService;
        _contactService = contactService;
        _pricingTierService = pricingTierService;
        _statementService = statementService;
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
    public async Task<IActionResult> Create()
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to create clients")
                .Build();
        }

        var model = new ClientFormDto();
        var pricingTiers = await _pricingTierService.GetActiveForSelectionAsync();
        ViewData["PricingTiers"] = pricingTiers;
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

        var pricingTiers = await _pricingTierService.GetActiveForSelectionAsync();
        ViewData["PricingTiers"] = pricingTiers;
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

        decimal? pricingTierDefaultMarkup = null;
        string? pricingTierName = null;
        
        if (client.PricingTierId.HasValue)
        {
            var tier = await _pricingTierService.GetByIdAsync(client.PricingTierId.Value);
            if (tier != null)
            {
                pricingTierDefaultMarkup = tier.DefaultMarkupPercentage;
                pricingTierName = tier.Name;
            }
        }

        return Json(new
        {
            id = client.Id,
            name = client.Name,
            email = client.Email,
            phone = client.Phone,
            pricingTierId = client.PricingTierId,
            pricingTierName = pricingTierName,
            pricingTierDefaultMarkup = pricingTierDefaultMarkup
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

    // ========== Contact Management (Phase 2C) ==========

    /// <summary>
    /// Get contacts list partial for a client.
    /// </summary>
    [HttpGet("clients/{clientId}/contacts")]
    public async Task<IActionResult> Contacts(int clientId)
    {
        if (!_permissions.CanViewClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to view client contacts")
                .Build();
        }

        var contacts = await _contactService.GetForClientAsync(clientId);
        ViewData["ClientId"] = clientId;
        return PartialView(ClientViews.Partials.ClientContacts, contacts);
    }

    /// <summary>
    /// Show add contact modal.
    /// </summary>
    [HttpGet("clients/{clientId}/contacts/add")]
    public IActionResult AddContact(int clientId)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to add contacts")
                .Build();
        }

        var model = new ClientContactFormDto { ClientId = clientId };
        return PartialView(ClientViews.Partials.ContactModal, model);
    }

    /// <summary>
    /// Create a new contact.
    /// </summary>
    [HttpPost("clients/contacts/add")]
    public async Task<IActionResult> AddContact([FromForm] ClientContactFormDto dto)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to add contacts")
                .Build();
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return SwapResponse()
                .WithErrorToast("Contact name is required")
                .Build();
        }

        HttpContext.Items["clientId"] = dto.ClientId;
        await _contactService.CreateAsync(dto);

        return SwapResponse()
            .WithSuccessToast("Contact added successfully")
            .WithTrigger(ClientEvents.Contact.Created)
            .Build();
    }

    /// <summary>
    /// Show edit contact modal.
    /// </summary>
    [HttpGet("clients/contacts/{id}/edit")]
    public async Task<IActionResult> EditContact(int id)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to edit contacts")
                .Build();
        }

        var model = await _contactService.GetFormDataAsync(id);
        if (model == null)
        {
            return SwapResponse()
                .WithErrorToast("Contact not found")
                .Build();
        }

        return PartialView(ClientViews.Partials.ContactModal, model);
    }

    /// <summary>
    /// Update an existing contact.
    /// </summary>
    [HttpPost("clients/contacts/{id}/edit")]
    public async Task<IActionResult> EditContact(int id, [FromForm] ClientContactFormDto dto)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to edit contacts")
                .Build();
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return SwapResponse()
                .WithErrorToast("Contact name is required")
                .Build();
        }

        HttpContext.Items["clientId"] = dto.ClientId;
        await _contactService.UpdateAsync(id, dto);

        return SwapResponse()
            .WithSuccessToast("Contact updated successfully")
            .WithTrigger(ClientEvents.Contact.Updated)
            .Build();
    }

    /// <summary>
    /// Delete a contact.
    /// </summary>
    [HttpPost("clients/contacts/{id}/delete")]
    public async Task<IActionResult> DeleteContact(int id)
    {
        if (!_permissions.CanManageClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to delete contacts")
                .Build();
        }

        var contact = await _contactService.GetByIdAsync(id);
        if (contact == null)
        {
            return SwapResponse()
                .WithErrorToast("Contact not found")
                .Build();
        }

        HttpContext.Items["clientId"] = contact.ClientId;
        await _contactService.DeleteAsync(id);

        return SwapResponse()
            .WithSuccessToast("Contact deleted successfully")
            .WithTrigger(ClientEvents.Contact.Deleted)
            .Build();
    }

    // ===== CLIENT STATEMENT & AGING (Phase 3B) =====

    [HttpGet]
    public async Task<IActionResult> Account(int id)
    {
        if (!_permissions.CanViewClients())
        {
            return RedirectToAction("AccessDenied", "Account");
        }

        var client = await _clientService.GetByIdAsync(id);
        if (client == null) return NotFound();

        ViewData["ClientId"] = id;
        return SwapView("Account", client);
    }

    [HttpGet]
    public async Task<IActionResult> ClientHeader(int clientId)
    {
        if (!_permissions.CanViewClients())
        {
            return SwapResponse()
                .WithErrorToast("You don't have permission to view clients")
                .Build();
        }

        var client = await _clientService.GetByIdAsync(clientId);
        if (client == null) return NotFound();

        ViewData["ClientId"] = clientId;
        return PartialView("_ClientHeader", client);
    }

    [HttpGet]
    public async Task<IActionResult> Statement(int clientId, DateTime? asOf = null)
    {
        var asOfDate = asOf ?? DateTime.Today;
        var statement = await _statementService.GetStatementAsync(clientId, asOfDate);
        return PartialView(ClientViews.Partials.ClientStatement, statement);
    }

    [HttpGet]
    public async Task<IActionResult> Aging(int clientId, DateTime? asOf = null)
    {
        var asOfDate = asOf ?? DateTime.Today;
        var aging = await _statementService.GetAgingAsync(clientId, asOfDate);
        return PartialView(ClientViews.Partials.ClientAging, aging);
    }

    [HttpGet]
    public async Task<IActionResult> StatementCsv(int clientId, DateTime? asOf = null)
    {
        var asOfDate = asOf ?? DateTime.Today;
        var statement = await _statementService.GetStatementAsync(clientId, asOfDate);

        var csv = new System.Text.StringBuilder();
        csv.AppendLine($"Client Statement - {statement.ClientName}");
        csv.AppendLine($"As of {asOfDate:yyyy-MM-dd}");
        csv.AppendLine();
        csv.AppendLine("Date,Reference,Description,Debit,Credit,Balance");

        foreach (var row in statement.Rows)
        {
            csv.AppendLine($"{row.Date:yyyy-MM-dd},{row.Reference},\"{row.Description}\",{row.Debit:F2},{row.Credit:F2},{row.Balance:F2}");
        }

        csv.AppendLine();
        csv.AppendLine("Aging Summary");
        csv.AppendLine($"Current (0-30 days),{statement.Aging.Current:F2}");
        csv.AppendLine($"31-60 days,{statement.Aging.Days31To60:F2}");
        csv.AppendLine($"61-90 days,{statement.Aging.Days61To90:F2}");
        csv.AppendLine($"Over 90 days,{statement.Aging.Over90:F2}");
        csv.AppendLine($"Total Outstanding,{statement.Aging.Total:F2}");

        var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
        var fileName = $"Statement_{statement.ClientName.Replace(" ", "_")}_{asOfDate:yyyyMMdd}.csv";
        
        return File(bytes, "text/csv", fileName);
    }
}
