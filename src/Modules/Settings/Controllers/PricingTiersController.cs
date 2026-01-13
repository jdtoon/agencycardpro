using AgencyCardPro.Modules.Clients.Services;
using AgencyCardPro.Modules.Settings.Events;
using AgencyCardPro.Modules.Settings.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Settings.Controllers;

[Authorize]
public class PricingTiersController : SwapController
{
    private readonly IPricingTierService _service;

    public PricingTiersController(IPricingTierService service)
    {
        _service = service;
    }

    [HttpGet("/settings/pricing-tiers")]
    public async Task<IActionResult> List()
    {
        var tiers = await _service.GetAllAsync();
        return PartialView(SettingsViews.Partials.PricingTierList, tiers);
    }

    [HttpGet("/settings/pricing-tiers/refresh")]
    public async Task<IActionResult> Refresh()
    {
        var tiers = await _service.GetAllAsync();
        return PartialView("_PricingTierTable", tiers);
    }

    [HttpGet("/settings/pricing-tiers/add")]
    public IActionResult Add()
    {
        var dto = new PricingTierFormDto
        {
            IsActive = true,
            DefaultMarkupPercentage = 10m
        };
        return PartialView(SettingsViews.Partials.PricingTierModal, dto);
    }

    [HttpPost("/settings/pricing-tiers/add")]
    public async Task<IActionResult> Add(PricingTierFormDto dto)
    {
        if (!ModelState.IsValid)
            return PartialView(SettingsViews.Partials.PricingTierModal, dto);

        await _service.CreateAsync(dto);

        return SwapEvent(SettingsEvents.Pricingtier.Created).Build();
    }

    [HttpGet("/settings/pricing-tiers/{id}/edit")]
    public async Task<IActionResult> Edit(int id)
    {
        var dto = await _service.GetByIdAsync(id);
        if (dto == null)
            return NotFound();

        return PartialView(SettingsViews.Partials.PricingTierModal, dto);
    }

    [HttpPost("/settings/pricing-tiers/{id}/edit")]
    public async Task<IActionResult> Edit(int id, PricingTierFormDto dto)
    {
        if (!ModelState.IsValid)
            return PartialView(SettingsViews.Partials.PricingTierModal, dto);

        await _service.UpdateAsync(id, dto);

        return SwapEvent(SettingsEvents.Pricingtier.Updated).Build();
    }

    [HttpPost("/settings/pricing-tiers/{id}/delete")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return SwapEvent(SettingsEvents.Pricingtier.Deleted).Build();
        }
        catch (InvalidOperationException ex)
        {
            return SwapResponse()
                .WithErrorToast(ex.Message)
                .Build();
        }
    }
}
