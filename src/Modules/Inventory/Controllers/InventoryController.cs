using AgencyCardPro.Infrastructure;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Inventory.Events;
using AgencyCardPro.Modules.Inventory.Services;
using AgencyCardPro.Modules.Inventory.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Inventory.Controllers;

[Authorize]
[RequirePermission("CanManageInventory")]
public class InventoryController : SwapController
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string? type = null, string? search = null)
    {
        var paginationDto = await _inventoryService.GetPaginatedAsync(page, pageSize, type, search);
        
        var filterDto = new InventoryFilterDto 
        { 
            Type = type, 
            Search = search, 
            PageSize = pageSize 
        };

        // Only perform partial updates if specifically targeting the grid
        if (Request.Headers.ContainsKey("HX-Request") && Request.Headers["HX-Target"] == InventoryElements.InventoryGrid)
        {
            ViewData["FilterModel"] = filterDto;
            return SwapResponse()
                .WithView(InventoryViews.Partials.InventoryGrid, paginationDto)
                .WithTrigger(InventoryEvents.State.Changed)
                .Build();
        }
            
        ViewData["FilterModel"] = filterDto;
        return SwapView(paginationDto);
    }

    [HttpGet]
    public IActionResult Search(string? type = null, string? search = null, int pageSize = 10)
    {
        var model = new InventoryFilterDto 
        { 
            Type = type, 
            Search = search, 
            PageSize = pageSize 
        };
        return PartialView(InventoryViews.Partials.InventorySearch, model);
    }

    [HttpGet]
    public IActionResult Tabs(string? type = null, string? search = null, int pageSize = 10)
    {
        var model = new InventoryFilterDto 
        { 
            Type = type, 
            Search = search, 
            PageSize = pageSize 
        };
        return PartialView(InventoryViews.Partials.InventoryTabs, model);
    }

    [HttpGet]
    public async Task<IActionResult> Pagination(int page = 1, int pageSize = 10, string? type = null, string? search = null)
    {
        var paginationDto = await _inventoryService.GetPaginatedAsync(page, pageSize, type, search);
        return PartialView(InventoryViews.Partials.InventoryPagination, paginationDto);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return SwapView(InventoryViews.Partials.CreateModal);
    }

    [HttpPost]
    public async Task<IActionResult> Create(InventoryItem item)
    {
        if (!ModelState.IsValid)
        {
            return SwapResponse()
                .WithView(InventoryViews.Partials.CreateModal, item)
                .WithErrorToast("Please fix the errors.")
                .Build();
        }

        await _inventoryService.CreateAsync(item);
        return SwapEvent(InventoryEvents.Item.Created).Build();
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _inventoryService.GetByIdAsync(id);
        if (item == null)
        {
            return SwapResponse()
                .WithErrorToast("Item not found.")
                .Build();
        }

        var dto = new InventoryItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            Supplier = item.Supplier,
            BaseCost = item.BaseCost,
            ImageUrl = item.ImageUrl,
            Type = item.Type.ToString(),
            Rating = item.Rating
        };

        return SwapView(InventoryViews.Partials.EditModal, dto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(InventoryItemDto dto)
    {
        try
        {
            await _inventoryService.UpdateAsync(dto.Id, dto);
            return SwapEvent(InventoryEvents.Item.Updated).Build();
        }
        catch (InvalidOperationException)
        {
            return SwapResponse()
                .WithErrorToast("Item not found.")
                .Build();
        }
    }

    [HttpGet]
    public async Task<IActionResult> DeleteConfirm(int id)
    {
        var item = await _inventoryService.GetByIdAsync(id);
        if (item == null)
        {
            return SwapResponse()
                .WithErrorToast("Item not found.")
                .Build();
        }

        var dto = new InventoryItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Type = item.Type.ToString()
        };

        return SwapView(InventoryViews.Partials.DeleteConfirmModal, dto);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _inventoryService.DeleteAsync(id);
            return SwapEvent(InventoryEvents.Item.Deleted).Build();
        }
        catch (InvalidOperationException)
        {
            return SwapResponse()
                .WithErrorToast("Item not found.")
                .Build();
        }
    }
}
