using AgencyCardPro.Data;
using AgencyCardPro.Infrastructure;
using AgencyCardPro.Modules.QuoteTemplates.Events;
using AgencyCardPro.Modules.QuoteTemplates.Services;
using AgencyCardPro.Modules.QuoteTemplates.Views;
using AgencyCardPro.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Modules.QuoteTemplates.Controllers;

/// <summary>
/// Controller for Quote PDF Template management.
/// Provides CRUD operations and the visual template designer.
/// </summary>
[Authorize]
[RequireFeature(nameof(FeatureFlags.QuoteTemplateBuilder))]
[RequirePermission("CanManageTemplates")]
public class QuoteTemplateController : SwapController
{
    private readonly IQuoteTemplateService _templateService;
    private readonly ILogger<QuoteTemplateController> _logger;

    public QuoteTemplateController(
        IQuoteTemplateService templateService,
        ILogger<QuoteTemplateController> logger)
    {
        _templateService = templateService;
        _logger = logger;
    }

    // ===== TEMPLATE LIST =====

    /// <summary>
    /// Main template list page.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] string? type = null,
        [FromQuery] int page = 1)
    {
        var filter = new QuoteTemplateFilterDto
        {
            Search = search,
            IsActive = status switch { "active" => true, "inactive" => false, _ => null },
            IsSystem = type switch { "system" => true, "custom" => false, _ => null }
        };
        
        var templates = await _templateService.GetTemplatesPaginatedAsync(filter, page, 12);
        
        ViewData["SearchTerm"] = search ?? "";
        ViewData["StatusFilter"] = status ?? "";
        ViewData["TypeFilter"] = type ?? "";
        
        return SwapView(templates);
    }

    /// <summary>
    /// Partial view for template list (for HTMX refresh).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] string? type = null,
        [FromQuery] int page = 1)
    {
        var filter = new QuoteTemplateFilterDto
        {
            Search = search,
            IsActive = status switch { "active" => true, "inactive" => false, _ => null },
            IsSystem = type switch { "system" => true, "custom" => false, _ => null }
        };
        
        var templates = await _templateService.GetTemplatesPaginatedAsync(filter, page, 12);
        
        ViewData["SearchTerm"] = search ?? "";
        ViewData["StatusFilter"] = status ?? "";
        ViewData["TypeFilter"] = type ?? "";
        
        return PartialView(QuoteTemplateViews.Partials.TemplateList, templates);
    }

    // ===== CREATE/EDIT MODAL =====

    /// <summary>
    /// Shows the create modal with default values.
    /// </summary>
    [HttpGet]
    public IActionResult CreateModal()
    {
        var dto = new QuoteTemplateDetailDto
        {
            Name = "New Template",
            IsActive = true,
            Definition = _templateService.GetDefaultDefinition()
        };
        return PartialView(QuoteTemplateViews.Partials.TemplateModal, dto);
    }

    /// <summary>
    /// Shows the edit modal for an existing template.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> EditModal(int id)
    {
        var template = await _templateService.GetTemplateByIdAsync(id);
        if (template == null) return NotFound();
        
        return PartialView(QuoteTemplateViews.Partials.TemplateModal, template);
    }

    /// <summary>
    /// Creates a new template.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] string name, [FromForm] string? description, [FromForm] string icon = "📄", [FromForm] bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(name))
            return SwapResponse().WithErrorToast("Template name is required").Build();

        var dto = new QuoteTemplateCreateDto
        {
            Name = name,
            Description = description,
            Icon = icon,
            IsActive = isActive,
            Definition = _templateService.GetDefaultDefinition()
        };

        var template = await _templateService.CreateTemplateAsync(dto);

        return SwapResponse()
            .WithSuccessToast($"Template '{template.Name}' created")
            .WithTrigger(QuoteTemplateEvents.Template.Created)
            .Build();
    }

    /// <summary>
    /// Updates an existing template's basic info.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Update(int id, [FromForm] string name, [FromForm] string? description, [FromForm] string icon = "📄", [FromForm] bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(name))
            return SwapResponse().WithErrorToast("Template name is required").Build();

        var existing = await _templateService.GetTemplateByIdAsync(id);
        if (existing == null)
            return SwapResponse().WithErrorToast("Template not found").Build();

        var dto = new QuoteTemplateCreateDto
        {
            Name = name,
            Description = description,
            Icon = icon,
            IsActive = isActive,
            Definition = existing.Definition
        };

        await _templateService.UpdateTemplateAsync(id, dto);

        return SwapResponse()
            .WithSuccessToast("Template updated")
            .WithTrigger(QuoteTemplateEvents.Template.Updated)
            .Build();
    }

    /// <summary>
    /// Deletes a template (system templates cannot be deleted).
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var template = await _templateService.GetTemplateByIdAsync(id);
        if (template == null)
            return SwapResponse().WithErrorToast("Template not found").Build();

        if (template.IsSystem)
            return SwapResponse().WithErrorToast("System templates cannot be deleted").Build();

        var deleted = await _templateService.DeleteTemplateAsync(id);
        if (!deleted)
            return SwapResponse().WithErrorToast("Failed to delete template").Build();

        return SwapResponse()
            .WithSuccessToast($"Template '{template.Name}' deleted")
            .WithTrigger(QuoteTemplateEvents.Template.Deleted)
            .Build();
    }

    /// <summary>
    /// Returns the duplicate modal for a template.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DuplicateModal(int id)
    {
        var template = await _templateService.GetTemplateByIdAsync(id);
        if (template == null)
            return SwapResponse().WithErrorToast("Template not found").Build();

        ViewData["SourceTemplateId"] = template.Id;
        ViewData["SuggestedName"] = $"{template.Name} (Copy)";
        return PartialView(QuoteTemplateViews.Partials.DuplicateModal);
    }

    /// <summary>
    /// Duplicates a template.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Duplicate(int id, [FromForm] string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            return SwapResponse().WithErrorToast("New template name is required").Build();

        var duplicate = await _templateService.DuplicateTemplateAsync(id, newName);
        if (duplicate == null)
            return SwapResponse().WithErrorToast("Failed to duplicate template").Build();

        return SwapResponse()
            .WithSuccessToast($"Template duplicated as '{newName}'")
            .WithTrigger(QuoteTemplateEvents.Template.Duplicated)
            .Build();
    }

    /// <summary>
    /// Toggles template active status.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var toggled = await _templateService.ToggleActiveAsync(id);
        if (!toggled)
            return SwapResponse().WithErrorToast("Failed to toggle template status").Build();

        return SwapResponse()
            .WithSuccessToast("Template status updated")
            .WithTrigger(QuoteTemplateEvents.Template.Toggled)
            .Build();
    }

    // ===== TEMPLATE DESIGNER =====

    /// <summary>
    /// Opens the visual template designer for a template.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Designer(int id)
    {
        var template = await _templateService.GetTemplateByIdAsync(id);
        if (template == null) return NotFound();

        if (template.IsSystem)
        {
            // Can't edit system templates - redirect with message
            TempData["ErrorMessage"] = "System templates cannot be edited. Duplicate the template first.";
            return RedirectToAction("Index");
        }

        return SwapView(QuoteTemplateViews.Designer, template);
    }

    /// <summary>
    /// Saves the template definition from the designer.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> SaveDefinition(int id, [FromBody] QuoteTemplateDefinition definition)
    {
        var existing = await _templateService.GetTemplateByIdAsync(id);
        if (existing == null)
            return SwapResponse().WithErrorToast("Template not found").Build();

        if (existing.IsSystem)
            return SwapResponse().WithErrorToast("System templates cannot be edited").Build();

        var dto = new QuoteTemplateCreateDto
        {
            Name = existing.Name,
            Description = existing.Description,
            IsActive = existing.IsActive,
            Definition = definition
        };

        await _templateService.UpdateTemplateAsync(id, dto);

        return SwapResponse()
            .WithSuccessToast("Template saved")
            .WithTrigger(QuoteTemplateEvents.Template.Updated)
            .Build();
    }

    /// <summary>
    /// Returns the block properties panel for a specific block type.
    /// </summary>
    [HttpGet]
    public IActionResult BlockProperties([FromQuery] string blockType)
    {
        ViewData["BlockType"] = blockType;
        return PartialView(QuoteTemplateViews.Partials.BlockProperties);
    }

    /// <summary>
    /// Renders a preview of the template with sample data.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Preview(int id)
    {
        try
        {
            var template = await _templateService.GetTemplateByIdAsync(id);
            if (template == null)
                return Content("<p>Template not found</p>", "text/html");

            // Create sample data for preview
            var sampleViewModel = CreateSampleViewModel();
            var html = await _templateService.RenderTemplateAsync(id, sampleViewModel);
            
            return Content(html, "text/html");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to preview template {TemplateId}", id);
            return Content($"<p>Preview error: {ex.Message}</p>", "text/html");
        }
    }

    // ===== TEMPLATE SELECTOR (for Quote Builder) =====

    /// <summary>
    /// Returns the template selector partial for the Quote Builder.
    /// Includes both legacy built-in templates and custom templates.
    /// </summary>
    [HttpGet]
    [AllowAnonymous] // Template selector needs to work for all authenticated users
    public async Task<IActionResult> Selector([FromQuery] string? selectedLayout = null, [FromQuery] int? selectedTemplateId = null)
    {
        var templates = await _templateService.GetTemplatesForSelectionAsync();
        ViewData["SelectedLayout"] = selectedLayout;
        ViewData["SelectedTemplateId"] = selectedTemplateId;
        return PartialView(QuoteTemplateViews.Partials.TemplateSelector, templates);
    }

    // ===== HELPERS =====

    private static AgencyCardPro.Modules.Quotes.Services.QuotePdfViewModel CreateSampleViewModel()
    {
        return new AgencyCardPro.Modules.Quotes.Services.QuotePdfViewModel
        {
            ReferenceNumber = "QT-2025-0001",
            ClientName = "John Smith",
            ClientEmail = "john.smith@example.com",
            ClientPhone = "+1 555 0123",
            CreatedAt = DateTime.UtcNow,
            ValidUntil = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)),
            AgencyName = "Sample Travel Agency",
            AgencyAddress = "123 Travel Street, City, Country",
            AgencyPhone = "+1 555 9999",
            AgencyEmail = "info@sampletravel.com",
            AgencyWebsite = "www.sampletravel.com",
            AgencyFooterText = "Terms & Conditions Apply. Rates subject to availability.",
            PrimaryColor = "#2563EB",
            CurrencyCode = "USD",
            CurrencySymbol = "$",
            MarkupPercentage = 10m,
            ShowImages = true,
            ShowMealPlan = true,
            ShowFooter = true,
            Notes = "Sample notes for the quote preview.",
            InventoryGroups = new List<AgencyCardPro.Modules.Quotes.Services.QuoteInventoryGroupDto>
            {
                new()
                {
                    Type = AgencyCardPro.Modules.Inventory.Entities.InventoryType.Hotel,
                    Items = new List<AgencyCardPro.Modules.Quotes.Services.QuoteItemDto>
                    {
                        new()
                        {
                            Name = "Sample Beach Resort",
                            Destination = "Maldives",
                            Rating = 5,
                            Type = AgencyCardPro.Modules.Inventory.Entities.InventoryType.Hotel,
                            MealPlan = "Bed & Breakfast",
                            MealPlanCode = "BB",
                            RoomTypes = new List<AgencyCardPro.Modules.Quotes.Services.QuoteRoomTypeDto>
                            {
                                new() { Id = 1, Code = "STD", Name = "Standard" },
                                new() { Id = 2, Code = "DLX", Name = "Deluxe" },
                                new() { Id = 3, Code = "STE", Name = "Suite" }
                            },
                            Seasons = new List<AgencyCardPro.Modules.Quotes.Services.QuoteSeasonDto>
                            {
                                new()
                                {
                                    Id = 1,
                                    Name = "Peak Season",
                                    StartDate = new DateOnly(2025, 12, 15),
                                    EndDate = new DateOnly(2026, 1, 15),
                                    Rates = new List<AgencyCardPro.Modules.Quotes.Services.QuoteRateDto>
                                    {
                                        new() { RoomTypeId = 1, SellingPrice = 350m },
                                        new() { RoomTypeId = 2, SellingPrice = 450m },
                                        new() { RoomTypeId = 3, SellingPrice = 650m }
                                    }
                                },
                                new()
                                {
                                    Id = 2,
                                    Name = "High Season",
                                    StartDate = new DateOnly(2025, 7, 1),
                                    EndDate = new DateOnly(2025, 8, 31),
                                    Rates = new List<AgencyCardPro.Modules.Quotes.Services.QuoteRateDto>
                                    {
                                        new() { RoomTypeId = 1, SellingPrice = 280m },
                                        new() { RoomTypeId = 2, SellingPrice = 380m },
                                        new() { RoomTypeId = 3, SellingPrice = 550m }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        };
    }
}
