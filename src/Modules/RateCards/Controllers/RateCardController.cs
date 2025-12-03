using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.RateCards.Events;
using AgencyCardPro.Modules.RateCards.Services;
using AgencyCardPro.Modules.RateCards.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;
using System.Security.Claims;
using System.Text.Json;

namespace AgencyCardPro.Modules.RateCards.Controllers;

[Authorize]
public class RateCardController : SwapController
{
    private readonly IRateCardService _rateCardService;
    private readonly IRateCardExportService _exportService;
    private readonly IRateCardTemplateService _templateService;

    public RateCardController(
        IRateCardService rateCardService, 
        IRateCardExportService exportService,
        IRateCardTemplateService templateService)
    {
        _rateCardService = rateCardService;
        _exportService = exportService;
        _templateService = templateService;
    }

    // ===== LIST VIEW =====
    
    [HttpGet]
    public async Task<IActionResult> Index(string? type = null, int? itemId = null, RateCardStatus? status = null, string? search = null)
    {
        ViewData["InventoryItems"] = await _rateCardService.GetInventoryItemsAsync();
        ViewData["SelectedType"] = type ?? "";
        ViewData["SelectedItemId"] = itemId;
        ViewData["SelectedStatus"] = status;
        ViewData["SearchTerm"] = search;
        
        return SwapView();
    }

    [HttpGet]
    public async Task<IActionResult> RateCardList(string? type = null, int? itemId = null, RateCardStatus? status = null, string? search = null, int page = 1, int pageSize = 12)
    {
        var filter = new RateCardFilterDto
        {
            Type = type,
            ItemId = itemId,
            Status = status,
            Search = search,
            Page = page,
            PageSize = pageSize
        };

        var rateCards = await _rateCardService.GetPaginatedListAsync(filter);
        var totalCount = await _rateCardService.GetTotalCountAsync(filter);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        ViewData["CurrentPage"] = page;
        ViewData["TotalPages"] = totalPages;
        ViewData["TotalCount"] = totalCount;
        ViewData["SearchTerm"] = search;
        ViewData["SelectedType"] = type;
        ViewData["SelectedItemId"] = itemId;
        ViewData["SelectedStatus"] = status;

        return PartialView(RateCardViews.Partials.RateCardList, rateCards);
    }

    [HttpGet]
    public async Task<IActionResult> ItemOptions(string? type)
    {
        if (string.IsNullOrEmpty(type) || !Enum.TryParse<InventoryType>(type, out var inventoryType))
        {
            return PartialView(RateCardViews.Partials.ItemOptions, (Type: (string?)null, Items: new List<InventoryItem>()));
        }

        var items = await _rateCardService.GetInventoryItemsByTypeAsync(inventoryType);
        return PartialView(RateCardViews.Partials.ItemOptions, (Type: type, Items: items));
    }

    /// <summary>
    /// Get inventory items for the Create modal's cascading dropdown (server-driven).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CreateItemOptions(string type)
    {
        if (string.IsNullOrEmpty(type) || !Enum.TryParse<InventoryType>(type, out var inventoryType))
        {
            return PartialView(RateCardViews.Partials.CreateItemOptions, (Type: "Hotel", Items: new List<InventoryItem>(), IsHotel: true));
        }

        var items = await _rateCardService.GetInventoryItemsByTypeAsync(inventoryType);
        
        // Include meal plans for hotel type
        if (inventoryType == InventoryType.Hotel)
        {
            ViewData["MealPlans"] = await _rateCardService.GetActiveMealPlansAsync();
        }
        
        return PartialView(RateCardViews.Partials.CreateItemOptions, (Type: type, Items: items, IsHotel: inventoryType == InventoryType.Hotel));
    }

    // ===== CREATE =====
    
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadFormDropdowns();
        ViewData["Templates"] = await _templateService.GetTemplatesForTypeAsync(InventoryType.Hotel);
        return PartialView(RateCardViews.Partials.CreateModal, new RateCard { Name = "", ContractCurrency = "ZAR" });
    }

    [HttpPost]
    public async Task<IActionResult> Create(RateCard model, int? templateId)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse().WithErrorToast("Name is required").Build();
        }

        if (model.InventoryItemId <= 0)
        {
            return SwapResponse().WithErrorToast("Please select an inventory item").Build();
        }

        var rateCard = await _rateCardService.CreateAsync(model);

        // Apply template if selected
        if (templateId.HasValue && templateId.Value > 0)
        {
            var templateDefs = await _templateService.GetSeasonsFromTemplateAsync(templateId.Value, DateTime.UtcNow.Year);
            var seasons = RateCardTemplateService.ApplyTemplateToYear(templateDefs, rateCard.Id, DateTime.UtcNow.Year);
            
            foreach (var season in seasons)
            {
                await _rateCardService.CreateSeasonAsync(season);
            }
        }

        return SwapResponse()
            .WithTrigger(RateCardEvents.Ratecard.Created)
            .WithNavigation($"/RateCard/Edit/{rateCard.Id}", target: ".main-content")
            .Build();
    }

    // ===== TEMPLATES =====

    /// <summary>
    /// Get templates for a specific inventory type (HTMX endpoint for cascading).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> TemplatesForType(string type)
    {
        if (string.IsNullOrEmpty(type) || !Enum.TryParse<InventoryType>(type, out var inventoryType))
        {
            return PartialView(RateCardViews.Partials.TemplateOptions, new List<RateCardTemplate>());
        }

        var templates = await _templateService.GetTemplatesForTypeAsync(inventoryType);
        return PartialView(RateCardViews.Partials.TemplateOptions, templates);
    }

    /// <summary>
    /// Show modal to save current rate card as a template.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SaveAsTemplateModal(int id)
    {
        var rateCard = await _rateCardService.GetWithSeasonsAsync(id);
        if (rateCard == null) return NotFound();

        return PartialView(RateCardViews.Partials.SaveAsTemplateModal, rateCard);
    }

    /// <summary>
    /// Create a new template from an existing rate card's season structure.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> SaveAsTemplate(int rateCardId, string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return SwapResponse().WithErrorToast("Template name is required").Build();
        }

        try
        {
            await _templateService.CreateFromRateCardAsync(rateCardId, name, description);
            return SwapResponse()
                .WithSuccessToast($"Template '{name}' created successfully")
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast($"Error creating template: {ex.Message}").Build();
        }
    }

    // ===== EDIT (Grid Editor) =====
    
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var rateCard = await _rateCardService.GetWithSeasonsAsync(id);
        if (rateCard == null) return NotFound();

        ViewData["RoomTypes"] = await _rateCardService.GetActiveRoomTypesAsync();
        ViewData["MealPlans"] = await _rateCardService.GetActiveMealPlansAsync();
        ViewData["Currencies"] = await _rateCardService.GetActiveCurrenciesAsync();

        return SwapView(rateCard);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateDetails(int id, string name, string contractCurrency, int? defaultMealPlanId, DateOnly? validFrom, DateOnly? validTo, string? notes)
    {
        await _rateCardService.UpdateDetailsAsync(id, name, contractCurrency, defaultMealPlanId, validFrom, validTo, notes);
        return SwapEvent(RateCardEvents.Ratecard.Updated).Build();
    }

    // ===== SEASONS =====
    
    [HttpGet]
    public async Task<IActionResult> RateGrid(int id)
    {
        var rateCard = await _rateCardService.GetFullDetailsAsync(id);
        if (rateCard == null) return NotFound();

        if (rateCard.InventoryItem?.Type == InventoryType.Hotel)
        {
            ViewData["RoomTypes"] = await _rateCardService.GetActiveRoomTypesAsync();
            return PartialView(RateCardViews.Partials.RateGrid, rateCard);
        }
        
        var inventoryType = rateCard.InventoryItem?.Type ?? InventoryType.Other;
        ViewData["RateCategories"] = await _rateCardService.GetRateCategoriesAsync(inventoryType);
        
        return PartialView(RateCardViews.Partials.RateGridSimple, rateCard);
    }

    [HttpGet]
    public async Task<IActionResult> CreateSeason(int rateCardId)
    {
        var rateCard = await _rateCardService.GetWithSeasonsAsync(rateCardId);
        
        ViewData["InventoryType"] = rateCard?.InventoryItem?.Type ?? InventoryType.Other;
        
        var season = new RateSeason
        {
            RateCardId = rateCardId,
            Name = "",
            StartDate = DateOnly.FromDateTime(DateTime.Today),
            EndDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(1))
        };
        return PartialView(RateCardViews.Partials.SeasonModal, season);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSeason(RateSeason model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse().WithErrorToast("Season name is required").Build();
        }

        if (model.EndDate <= model.StartDate)
        {
            return SwapResponse().WithErrorToast("End date must be after start date").Build();
        }

        if (await _rateCardService.HasOverlappingSeasonsAsync(model.RateCardId, model.Id, model.StartDate, model.EndDate))
        {
            return SwapResponse().WithErrorToast("Season dates overlap with an existing season").Build();
        }

        await _rateCardService.CreateSeasonAsync(model);
        return SwapEvent(RateCardEvents.Ratecard.Season.Added).Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditSeason(int id)
    {
        var season = await _rateCardService.GetSeasonWithRateCardAsync(id);
        if (season == null) return NotFound();
        
        ViewData["InventoryType"] = season.RateCard?.InventoryItem?.Type ?? InventoryType.Other;
        
        return PartialView(RateCardViews.Partials.SeasonModal, season);
    }

    [HttpPost]
    public async Task<IActionResult> EditSeason(RateSeason model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse().WithErrorToast("Season name is required").Build();
        }

        if (model.EndDate <= model.StartDate)
        {
            return SwapResponse().WithErrorToast("End date must be after start date").Build();
        }

        // Get the existing season to get rateCardId for overlap check
        var existingSeason = await _rateCardService.GetSeasonWithRateCardAsync(model.Id);
        
        if (existingSeason != null && await _rateCardService.HasOverlappingSeasonsAsync(existingSeason.RateCardId, model.Id, model.StartDate, model.EndDate))
        {
            return SwapResponse().WithErrorToast("Season dates overlap with an existing season").Build();
        }

        await _rateCardService.UpdateSeasonAsync(model);
        return SwapEvent(RateCardEvents.Ratecard.Season.Updated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteSeason(int id)
    {
        await _rateCardService.DeleteSeasonAsync(id);
        return SwapEvent(RateCardEvents.Ratecard.Season.Deleted).Build();
    }

    // ===== RATES (Cell Updates) =====

    [HttpPost]
    public async Task<IActionResult> ToggleRoomIncluded(int id, int roomTypeId)
    {
        await _rateCardService.ToggleRoomIncludedAsync(id, roomTypeId);
        return SwapEvent(RateCardEvents.Ratecard.Season.Updated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> ToggleRateIncluded(int seasonId, int rateCategoryId)
    {
        await _rateCardService.ToggleRateIncludedAsync(seasonId, rateCategoryId);
        return SwapEvent(RateCardEvents.Ratecard.Rate.Changed).Build();
    }
    
    [HttpPost]
    public async Task<IActionResult> UpdateRateField(int seasonId, int roomTypeId, string field, decimal? value)
    {
        await _rateCardService.UpdateRateFieldAsync(seasonId, roomTypeId, field, value);
        return SwapEvent(RateCardEvents.Ratecard.Rate.Changed).Build();
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSimpleRate(int seasonId, int? rateCategoryId, decimal rate)
    {
        try
        {
            await _rateCardService.UpdateSimpleRateAsync(seasonId, rateCategoryId, rate);
            return SwapEvent(RateCardEvents.Ratecard.Rate.Changed).Build();
        }
        catch (InvalidOperationException ex)
        {
            return SwapResponse().WithErrorToast(ex.Message).Build();
        }
    }

    // ===== STATUS CHANGES =====
    
    [HttpPost]
    public async Task<IActionResult> Activate(int id, bool forceOverlap = false)
    {
        try
        {
            var result = await _rateCardService.ActivateAsync(id, forceOverlap);
            
            if (!result.IsSuccess)
            {
                return SwapResponse().WithErrorToast(result.Message ?? "Activation failed").Build();
            }
            
            var rateCard = await _rateCardService.GetByIdAsync(id);
            var response = SwapResponse()
                .AlsoUpdate(RateCardElements.HeaderActions, RateCardViews.Partials.HeaderActions, rateCard)
                .AlsoUpdate(RateCardElements.StatusBadge, RateCardViews.Partials.StatusBadge, rateCard)
                .WithTrigger(RateCardEvents.Ratecard.Activated);
                
            // If it's a warning, show it but still succeed
            if (result.IsWarning && !string.IsNullOrEmpty(result.Message))
            {
                response.WithWarningToast($"⚠️ {result.Message}");
            }
            
            return response.Build();
        }
        catch (InvalidOperationException ex)
        {
            return SwapResponse().WithErrorToast(ex.Message).Build();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Archive(int id)
    {
        await _rateCardService.ArchiveAsync(id);
        var rateCard = await _rateCardService.GetByIdAsync(id);
        return SwapResponse()
            .AlsoUpdate(RateCardElements.HeaderActions, RateCardViews.Partials.HeaderActions, rateCard)
            .AlsoUpdate(RateCardElements.StatusBadge, RateCardViews.Partials.StatusBadge, rateCard)
            .WithTrigger(RateCardEvents.Ratecard.Updated)
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> SetDraft(int id)
    {
        await _rateCardService.SetDraftAsync(id);
        var rateCard = await _rateCardService.GetByIdAsync(id);
        return SwapResponse()
            .AlsoUpdate(RateCardElements.HeaderActions, RateCardViews.Partials.HeaderActions, rateCard)
            .AlsoUpdate(RateCardElements.StatusBadge, RateCardViews.Partials.StatusBadge, rateCard)
            .WithTrigger(RateCardEvents.Ratecard.Archived)
            .Build();
    }

    // ===== DELETE =====
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _rateCardService.DeleteAsync(id);

        return SwapResponse()
            .WithTrigger(RateCardEvents.Ratecard.Deleted)
            .WithSuccessToast("Rate card deleted!")
            .WithNavigation("/RateCard", target: ".main-content")
            .Build();
    }

    // ===== DUPLICATE =====
    
    [HttpPost]
    public async Task<IActionResult> Duplicate(int id)
    {
        var newRateCard = await _rateCardService.DuplicateAsync(id);

        return SwapResponse()
            .WithTrigger(RateCardEvents.Ratecard.Created)
            .WithSuccessToast("Rate card duplicated!")
            .WithNavigation($"/RateCard/Edit/{newRateCard.Id}", target: ".main-content")
            .Build();
    }

    // ===== DUPLICATE WITH DATE SHIFT =====
    
    [HttpGet]
    public IActionResult DuplicateWithDateShiftModal(int id)
    {
        ViewData["RateCardId"] = id;
        return PartialView(RateCardViews.Partials.DuplicateDateShiftModal);
    }
    
    [HttpPost]
    public async Task<IActionResult> DuplicateWithDateShift(int id, int monthsToShift)
    {
        var newRateCard = await _exportService.DuplicateWithDateShiftAsync(id, monthsToShift);

        return SwapResponse()
            .WithTrigger(RateCardEvents.Ratecard.Created)
            .WithSuccessToast($"Rate card duplicated with dates shifted by {monthsToShift} months!")
            .WithNavigation($"/RateCard/Edit/{newRateCard.Id}", target: ".main-content")
            .Build();
    }

    // ===== EXPORT =====
    
    [HttpGet]
    public async Task<IActionResult> Export(int id)
    {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? User.Identity?.Name;
        var exportFile = await _exportService.ExportSingleAsync(id, userEmail);
        
        var json = JsonSerializer.Serialize(exportFile, new JsonSerializerOptions 
        { 
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        var rateCard = await _rateCardService.GetByIdAsync(id);
        var fileName = $"ratecard-{SanitizeFileName(rateCard?.Name ?? "export")}-{DateTime.UtcNow:yyyyMMdd}.json";
        
        return File(System.Text.Encoding.UTF8.GetBytes(json), "application/json", fileName);
    }
    
    [HttpGet]
    public async Task<IActionResult> ExportBulk([FromQuery] string ids)
    {
        if (string.IsNullOrEmpty(ids))
        {
            return BadRequest("No rate cards selected");
        }
        
        var idList = ids.Split(',')
            .Select(s => int.TryParse(s, out var i) ? i : 0)
            .Where(i => i > 0)
            .ToList();
        
        if (!idList.Any())
        {
            return BadRequest("No valid rate card IDs");
        }
        
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? User.Identity?.Name;
        var exportFile = await _exportService.ExportBulkAsync(idList, userEmail);
        
        var json = JsonSerializer.Serialize(exportFile, new JsonSerializerOptions 
        { 
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        var fileName = $"ratecards-export-{DateTime.UtcNow:yyyyMMdd}.json";
        
        return File(System.Text.Encoding.UTF8.GetBytes(json), "application/json", fileName);
    }
    
    [HttpGet]
    public async Task<IActionResult> ExportAll()
    {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? User.Identity?.Name;
        var exportFile = await _exportService.ExportAllAsync(userEmail);
        
        var json = JsonSerializer.Serialize(exportFile, new JsonSerializerOptions 
        { 
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
        
        var fileName = $"ratecards-all-{DateTime.UtcNow:yyyyMMdd}.json";
        
        return File(System.Text.Encoding.UTF8.GetBytes(json), "application/json", fileName);
    }
    
    // ===== CSV EXPORT =====
    
    [HttpGet]
    public async Task<IActionResult> ExportCsv(int id)
    {
        var csv = await _exportService.ExportSingleToCsvAsync(id);
        var rateCard = await _rateCardService.GetByIdAsync(id);
        var fileName = $"ratecard-{SanitizeFileName(rateCard?.Name ?? "export")}-{DateTime.UtcNow:yyyyMMdd}.csv";
        
        return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
    }
    
    [HttpGet]
    public async Task<IActionResult> ExportBulkCsv([FromQuery] string ids)
    {
        if (string.IsNullOrEmpty(ids))
        {
            return BadRequest("No rate cards selected");
        }
        
        var idList = ids.Split(',')
            .Select(s => int.TryParse(s, out var i) ? i : 0)
            .Where(i => i > 0)
            .ToList();
        
        if (!idList.Any())
        {
            return BadRequest("No valid rate card IDs");
        }
        
        var csv = await _exportService.ExportBulkToCsvAsync(idList);
        var fileName = $"ratecards-export-{DateTime.UtcNow:yyyyMMdd}.csv";
        
        return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
    }
    
    [HttpGet]
    public async Task<IActionResult> ExportAllCsv()
    {
        var csv = await _exportService.ExportAllToCsvAsync();
        var fileName = $"ratecards-all-{DateTime.UtcNow:yyyyMMdd}.csv";
        
        return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
    }
    
    // ===== CSV IMPORT =====
    
    [HttpGet]
    public async Task<IActionResult> ImportCsvModal(int id)
    {
        var rateCard = await _rateCardService.GetByIdAsync(id);
        if (rateCard == null)
        {
            return NotFound();
        }
        
        ViewData["RateCardId"] = id;
        ViewData["RateCardName"] = rateCard.Name;
        return PartialView(RateCardViews.Partials.ImportCsvModal);
    }
    
    [HttpPost]
    public async Task<IActionResult> ImportCsvPreview(int rateCardId, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return SwapResponse().WithErrorToast("Please select a CSV file to import").Build();
        }
        
        try
        {
            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            var csvContent = await reader.ReadToEndAsync();
            
            var preview = await _exportService.ValidateCsvImportAsync(csvContent, rateCardId);
            
            // Store the CSV content in TempData for the actual import
            TempData["ImportCsvContent"] = csvContent;
            TempData["ImportCsvRateCardId"] = rateCardId;
            
            return PartialView(RateCardViews.Partials.ImportCsvPreview, preview);
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast($"Error reading file: {ex.Message}").Build();
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> ExecuteCsvImport()
    {
        var csvContent = TempData["ImportCsvContent"] as string;
        var rateCardId = TempData["ImportCsvRateCardId"] as int? ?? 0;
        
        if (string.IsNullOrEmpty(csvContent) || rateCardId == 0)
        {
            return SwapResponse().WithErrorToast("Import session expired. Please upload the file again.").Build();
        }
        
        try
        {
            var result = await _exportService.ExecuteCsvImportAsync(csvContent, rateCardId);
            
            if (!result.Success)
            {
                return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Import failed").Build();
            }
            
            var message = $"Updated {result.ImportedCount} rate(s)";
            if (result.SkippedCount > 0)
            {
                message += $", skipped {result.SkippedCount}";
            }
            
            return SwapResponse()
                .WithTrigger(RateCardEvents.Ratecard.Rate.Changed)
                .WithSuccessToast(message)
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast($"Import failed: {ex.Message}").Build();
        }
    }
    
    // ===== IMPORT =====
    
    [HttpGet]
    public IActionResult ImportModal()
    {
        return PartialView(RateCardViews.Partials.ImportModal);
    }
    
    [HttpPost]
    public async Task<IActionResult> ImportPreview(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return SwapResponse().WithErrorToast("Please select a file to import").Build();
        }
        
        try
        {
            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();
            
            var exportFile = JsonSerializer.Deserialize<RateCardExportFile>(json, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true
            });
            
            if (exportFile == null)
            {
                return SwapResponse().WithErrorToast("Invalid file format").Build();
            }
            
            var preview = await _exportService.ValidateImportAsync(exportFile);
            
            // Store the file content in TempData for the actual import
            TempData["ImportFileContent"] = json;
            
            return PartialView(RateCardViews.Partials.ImportPreview, preview);
        }
        catch (JsonException)
        {
            return SwapResponse().WithErrorToast("Invalid JSON format").Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast($"Error reading file: {ex.Message}").Build();
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> ExecuteImport([FromForm] string? duplicateActions)
    {
        var json = TempData["ImportFileContent"] as string;
        if (string.IsNullOrEmpty(json))
        {
            return SwapResponse().WithErrorToast("Import session expired. Please upload the file again.").Build();
        }
        
        try
        {
            var exportFile = JsonSerializer.Deserialize<RateCardExportFile>(json, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true
            });
            
            if (exportFile == null)
            {
                return SwapResponse().WithErrorToast("Invalid file format").Build();
            }
            
            // Parse duplicate actions
            Dictionary<int, string>? actions = null;
            if (!string.IsNullOrEmpty(duplicateActions))
            {
                actions = JsonSerializer.Deserialize<Dictionary<int, string>>(duplicateActions);
            }
            
            var result = await _exportService.ExecuteImportAsync(exportFile, actions);
            
            if (!result.Success)
            {
                return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Import failed").Build();
            }
            
            var message = $"Imported {result.ImportedCount} rate card(s)";
            if (result.SkippedCount > 0)
            {
                message += $", skipped {result.SkippedCount}";
            }
            
            return SwapResponse()
                .WithTrigger(RateCardEvents.Ratecard.Data.Changed)
                .WithSuccessToast(message)
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast($"Import failed: {ex.Message}").Build();
        }
    }

    // ===== HELPERS =====
    
    private async Task LoadFormDropdowns()
    {
        ViewData["InventoryItems"] = await _rateCardService.GetInventoryItemsAsync();
        ViewData["MealPlans"] = await _rateCardService.GetActiveMealPlansAsync();
        ViewData["Currencies"] = await _rateCardService.GetActiveCurrenciesAsync();
    }
    
    private static string SanitizeFileName(string name)
    {
        var invalid = System.IO.Path.GetInvalidFileNameChars();
        return string.Join("", name.Where(c => !invalid.Contains(c))).Replace(" ", "-").ToLowerInvariant();
    }
}
