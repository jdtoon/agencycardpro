using AgencyCardPro.Data;
using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Modules.Email.Services;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Onboarding.Services;
using AgencyCardPro.Modules.Quotes.Services;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.RateCards.Services;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Onboarding.Controllers;

[Authorize]
public class OnboardingController : SwapController
{
    private const string CompletedKey = "OnboardingWizardCompleted";
    private const string SupplierIdKey = "OnboardingSupplierId";
    private const string InventoryItemIdKey = "OnboardingInventoryItemId";
    private const string RateCardIdKey = "OnboardingRateCardId";
    private const string QuoteIdKey = "OnboardingQuoteId";
    private const string ClientIdKey = "OnboardingClientId";

    private readonly AppDbContext _db;
    private readonly IRateCardService _rateCardService;
    private readonly IRateCardTemplateService _templateService;
    private readonly IQuoteService _quoteService;
    private readonly IQuoteNumberingService _quoteNumbering;

    public OnboardingController(
        AppDbContext db,
        IRateCardService rateCardService,
        IRateCardTemplateService templateService,
        IQuoteService quoteService,
        IQuoteNumberingService quoteNumbering)
    {
        _db = db;
        _rateCardService = rateCardService;
        _templateService = templateService;
        _quoteService = quoteService;
        _quoteNumbering = quoteNumbering;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] int step = 1)
    {
        var isCompleted = await IsCompletedAsync();

        var model = new OnboardingWizardModel
        {
            Step = isCompleted ? 6 : ClampStep(step),
            IsCompleted = isCompleted
        };

        await LoadViewDataAsync(model.Step);
        return SwapView("Index", model);
    }

    [HttpPost]
    public async Task<IActionResult> SaveStep1(
        string agencyName,
        string? logoUrl,
        string? address,
        string? phone,
        string? email,
        string? website,
        string? primaryColor,
        string? secondaryColor)
    {
        if (string.IsNullOrWhiteSpace(agencyName))
        {
            return SwapResponse().WithErrorToast("Agency name is required").Build();
        }

        var settings = await _db.AgencySettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new AgencySettings();
            _db.AgencySettings.Add(settings);
        }

        settings.AgencyName = agencyName;
        settings.LogoUrl = logoUrl;
        settings.Address = address;
        settings.Phone = phone;
        settings.Email = email;
        settings.Website = website;
        settings.PrimaryColor = string.IsNullOrWhiteSpace(primaryColor) ? settings.PrimaryColor : primaryColor;
        settings.SecondaryColor = string.IsNullOrWhiteSpace(secondaryColor) ? settings.SecondaryColor : secondaryColor;
        settings.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return SwapResponse()
            .WithSuccessToast("Company setup saved")
            .WithNavigation("/Onboarding?step=2", target: ".main-content")
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> SaveStep2(
        string name,
        string? contactName,
        string? contactEmail,
        string? contactPhone,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return SwapResponse().WithErrorToast("Supplier name is required").Build();
        }

        var existingId = await GetIntSettingAsync(SupplierIdKey);
        Supplier supplier;

        if (existingId.HasValue)
        {
            supplier = await _db.Suppliers.FindAsync(existingId.Value) ?? new Supplier { Name = name };
            if (supplier.Id == 0)
            {
                _db.Suppliers.Add(supplier);
            }
        }
        else
        {
            supplier = new Supplier { Name = name };
            _db.Suppliers.Add(supplier);
        }

        supplier.Name = name;
        supplier.ContactName = contactName;
        supplier.ContactEmail = contactEmail;
        supplier.ContactPhone = contactPhone;
        supplier.Notes = notes;
        supplier.IsActive = true;

        await _db.SaveChangesAsync();
        await SetSettingAsync(SupplierIdKey, supplier.Id.ToString());

        return SwapResponse()
            .WithSuccessToast("Supplier saved")
            .WithNavigation("/Onboarding?step=3", target: ".main-content")
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> SaveStep3(
        string name,
        InventoryType type,
        int? rating,
        int? supplierId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return SwapResponse().WithErrorToast("Inventory name is required").Build();
        }

        // Resolve supplier
        var resolvedSupplierId = supplierId;
        if (!resolvedSupplierId.HasValue || resolvedSupplierId.Value <= 0)
        {
            resolvedSupplierId = await GetIntSettingAsync(SupplierIdKey);
        }

        Supplier? supplier = null;
        if (resolvedSupplierId.HasValue && resolvedSupplierId.Value > 0)
        {
            supplier = await _db.Suppliers.FindAsync(resolvedSupplierId.Value);
        }

        var existingId = await GetIntSettingAsync(InventoryItemIdKey);
        InventoryItem item;

        if (existingId.HasValue)
        {
            item = await _db.InventoryItems.FindAsync(existingId.Value) ?? new InventoryItem { Name = name };
            if (item.Id == 0)
            {
                _db.InventoryItems.Add(item);
            }
        }
        else
        {
            item = new InventoryItem { Name = name };
            _db.InventoryItems.Add(item);
        }

        item.Name = name;
        item.Type = type;
        item.Rating = rating;

        // Prefer new FK fields, but keep legacy Supplier string in sync for older screens.
        item.SupplierId = supplier?.Id;
        item.Supplier = supplier?.Name;

        await _db.SaveChangesAsync();
        await SetSettingAsync(InventoryItemIdKey, item.Id.ToString());

        return SwapResponse()
            .WithSuccessToast("Inventory item saved")
            .WithNavigation("/Onboarding?step=4", target: ".main-content")
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> SaveStep4(
        string name,
        string contractCurrency,
        int? templateId,
        DateOnly? validFrom,
        DateOnly? validTo,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return SwapResponse().WithErrorToast("Rate card name is required").Build();
        }

        if (string.IsNullOrWhiteSpace(contractCurrency))
        {
            return SwapResponse().WithErrorToast("Contract currency is required").Build();
        }

        var inventoryItemId = await GetIntSettingAsync(InventoryItemIdKey);
        if (!inventoryItemId.HasValue)
        {
            return SwapResponse().WithErrorToast("Please complete Step 3 first").Build();
        }

        var existingRateCardId = await GetIntSettingAsync(RateCardIdKey);
        RateCard rateCard;

        if (existingRateCardId.HasValue)
        {
            rateCard = await _db.RateCards
                .Include(r => r.Seasons)
                .FirstOrDefaultAsync(r => r.Id == existingRateCardId.Value)
                ?? new RateCard { Name = name, ContractCurrency = contractCurrency, InventoryItemId = inventoryItemId.Value };

            if (rateCard.Id == 0)
            {
                await _rateCardService.CreateAsync(rateCard);
            }
        }
        else
        {
            rateCard = new RateCard
            {
                Name = name,
                ContractCurrency = contractCurrency,
                InventoryItemId = inventoryItemId.Value,
                ValidFrom = validFrom,
                ValidTo = validTo,
                Notes = notes
            };

            await _rateCardService.CreateAsync(rateCard);
        }

        // Update fields
        await _rateCardService.UpdateDetailsAsync(
            rateCard.Id,
            name,
            contractCurrency,
            defaultMealPlanId: null,
            validFrom,
            validTo,
            notes);

        // Apply template only if selected and card has no seasons yet
        if (templateId.HasValue && templateId.Value > 0)
        {
            var hasSeasons = await _db.RateSeasons.AnyAsync(s => s.RateCardId == rateCard.Id);
            if (!hasSeasons)
            {
                var templateDefs = await _templateService.GetSeasonsFromTemplateAsync(templateId.Value, DateTime.UtcNow.Year);
                var seasons = RateCardTemplateService.ApplyTemplateToYear(templateDefs, rateCard.Id, DateTime.UtcNow.Year);

                foreach (var season in seasons)
                {
                    await _rateCardService.CreateSeasonAsync(season);
                }
            }
        }

        await SetSettingAsync(RateCardIdKey, rateCard.Id.ToString());

        return SwapResponse()
            .WithSuccessToast("Rate card saved")
            .WithNavigation("/Onboarding?step=5", target: ".main-content")
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> FinishStep5(
        int? existingClientId,
        string? clientName,
        string? clientEmail,
        string? clientPhone,
        string? clientCompany)
    {
        var rateCardId = await GetIntSettingAsync(RateCardIdKey);
        if (!rateCardId.HasValue)
        {
            return SwapResponse().WithErrorToast("Please complete Step 4 first").Build();
        }

        // Resolve client (existing selection OR create new)
        AgencyCardPro.Modules.Clients.Entities.Client? client = null;
        if (existingClientId.HasValue && existingClientId.Value > 0)
        {
            client = await _db.Clients.FindAsync(existingClientId.Value);
            if (client == null)
            {
                return SwapResponse().WithErrorToast("Selected client not found").Build();
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(clientName))
            {
                return SwapResponse().WithErrorToast("Client name is required").Build();
            }

            // If email matches an existing client, reuse it instead of creating a duplicate.
            if (!string.IsNullOrWhiteSpace(clientEmail))
            {
                var normalized = clientEmail.Trim().ToLower();
                client = await _db.Clients.FirstOrDefaultAsync(c => c.Email != null && c.Email.ToLower() == normalized);
            }

            if (client == null)
            {
                client = new AgencyCardPro.Modules.Clients.Entities.Client
                {
                    Name = clientName.Trim(),
                    Email = string.IsNullOrWhiteSpace(clientEmail) ? null : clientEmail.Trim(),
                    Phone = string.IsNullOrWhiteSpace(clientPhone) ? null : clientPhone.Trim(),
                    Company = string.IsNullOrWhiteSpace(clientCompany) ? null : clientCompany.Trim(),
                    UpdatedAt = DateTime.UtcNow
                };

                _db.Clients.Add(client);
                await _db.SaveChangesAsync();
            }
        }

        await SetSettingAsync(ClientIdKey, client.Id.ToString());

        var existingQuoteId = await GetIntSettingAsync(QuoteIdKey);
        if (existingQuoteId.HasValue)
        {
            // If the draft quote already exists, update it with the client.
            var existingQuote = await _db.Quotes.FindAsync(existingQuoteId.Value);
            if (existingQuote != null)
            {
                existingQuote.ClientId = client.Id;
                existingQuote.ClientName = client.Name;
                existingQuote.ClientEmail = client.Email;
                existingQuote.ClientPhone = client.Phone;
                existingQuote.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }

            await SetCompletedAsync();
            return SwapResponse()
                .WithNavigation($"/Quote/Builder?id={existingQuoteId.Value}", target: ".main-content")
                .Build();
        }

        var reference = await _quoteNumbering.GenerateNextReferenceAsync();

        var config = new QuoteConfigDto
        {
            ClientId = client.Id,
            ClientName = client.Name,
            ClientEmail = client.Email,
            ClientPhone = client.Phone,
            RateCardIds = new List<int> { rateCardId.Value }
        };

        var quote = await _quoteService.SaveQuoteAsync(config, quoteId: null, referenceNumber: reference);
        await SetSettingAsync(QuoteIdKey, quote.Id.ToString());
        await SetCompletedAsync();

        return SwapResponse()
            .WithSuccessToast("Onboarding complete")
            .WithNavigation($"/Quote/Builder?id={quote.Id}", target: ".main-content")
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> Skip([FromForm] int toStep)
    {
        var step = ClampStep(toStep);
        return SwapResponse()
            .WithNavigation($"/Onboarding?step={step}", target: ".main-content")
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> SkipAndFinish()
    {
        await SetCompletedAsync();
        return SwapResponse()
            .WithSuccessToast("Onboarding skipped")
            .WithNavigation("/", target: ".main-content")
            .Build();
    }

    private static int ClampStep(int step) => step < 1 ? 1 : step > 5 ? 5 : step;

    private async Task LoadViewDataAsync(int step)
    {
        var settings = await _db.AgencySettings.FirstOrDefaultAsync() ?? new AgencySettings();
        ViewData["AgencySettings"] = settings;

        var supplierId = await GetIntSettingAsync(SupplierIdKey);
        ViewData["Supplier"] = supplierId.HasValue ? await _db.Suppliers.FindAsync(supplierId.Value) : null;
        ViewData["Suppliers"] = await _db.Suppliers.OrderBy(x => x.Name).ToListAsync();

        var itemId = await GetIntSettingAsync(InventoryItemIdKey);
        ViewData["InventoryItem"] = itemId.HasValue ? await _db.InventoryItems.FindAsync(itemId.Value) : null;

        var rateCardId = await GetIntSettingAsync(RateCardIdKey);
        ViewData["RateCard"] = rateCardId.HasValue ? await _db.RateCards.FindAsync(rateCardId.Value) : null;

        if (step == 4)
        {
            InventoryType type = InventoryType.Hotel;
            if (itemId.HasValue)
            {
                var inv = await _db.InventoryItems.FindAsync(itemId.Value);
                if (inv != null) type = inv.Type;
            }

            ViewData["Templates"] = await _templateService.GetTemplatesForTypeAsync(type);
            ViewData["Currencies"] = await _rateCardService.GetActiveCurrenciesAsync();
        }

        if (step == 5)
        {
            var quoteId = await GetIntSettingAsync(QuoteIdKey);
            ViewData["QuoteId"] = quoteId;

            var clientId = await GetIntSettingAsync(ClientIdKey);
            ViewData["ClientId"] = clientId;
            ViewData["Clients"] = await _db.Clients
                .OrderBy(c => c.Name)
                .Take(50)
                .ToListAsync();
        }
    }

    private async Task<bool> IsCompletedAsync()
    {
        return await _db.SystemSettings.AnyAsync(s => s.Key == CompletedKey);
    }

    private async Task SetCompletedAsync()
    {
        await SetSettingAsync(CompletedKey, DateTime.UtcNow.ToString("O"));
    }

    private async Task<int?> GetIntSettingAsync(string key)
    {
        var value = await _db.SystemSettings
            .Where(s => s.Key == key)
            .Select(s => s.Value)
            .FirstOrDefaultAsync();

        return int.TryParse(value, out var parsed) ? parsed : null;
    }

    private async Task SetSettingAsync(string key, string value)
    {
        var existing = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Key == key);
        if (existing == null)
        {
            _db.SystemSettings.Add(new SystemSetting { Key = key, Value = value });
        }
        else
        {
            existing.Value = value;
        }

        await _db.SaveChangesAsync();
    }
}
