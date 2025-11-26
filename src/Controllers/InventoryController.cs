using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Events;
using AgencyCardPro.Models;
using AgencyCardPro.ViewDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Controllers;

public class InventoryController : SwapController
{
    private readonly AppDbContext _context;

    public InventoryController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string? type = null, string? search = null)
    {
        var query = _context.InventoryItems.AsQueryable();

        // Parse the type string to enum if provided
        InventoryType? inventoryType = null;
        if (!string.IsNullOrEmpty(type) && Enum.TryParse<InventoryType>(type, out var parsedType))
        {
            inventoryType = parsedType;
            query = query.Where(x => x.Type == parsedType);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(term) || (x.Supplier != null && x.Supplier.ToLower().Contains(term)));
        }

        // Ensure valid page size
        if (pageSize < 5) pageSize = 5;
        if (pageSize > 50) pageSize = 50;

        var items = await PaginatedList<InventoryItem>.CreateAsync(
            query.OrderByDescending(x => x.Id), page, pageSize);

        var itemDtos = items.Select(x => new InventoryItemDto
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            Supplier = x.Supplier,
            BaseCost = x.BaseCost,
            ImageUrl = x.ImageUrl,
            Type = x.Type.ToString()
        }).ToList();

        var paginationDto = new InventoryPaginationDto<InventoryItemDto>
        {
            Items = itemDtos,
            PageIndex = items.PageIndex,
            TotalPages = items.TotalPages
        };

        var filterDto = new InventoryFilterDto 
        { 
            Type = type, 
            Search = search, 
            PageSize = pageSize 
        };

        // Only perform partial updates if specifically targeting the grid
        // Otherwise (e.g. sidebar navigation), return the full Index view
        if (Request.Headers.ContainsKey("HX-Request") && Request.Headers["HX-Target"] == "inventory-grid")
        {
            ViewData["FilterModel"] = filterDto;
            return SwapResponse()
                .WithView("_InventoryGrid", paginationDto)
                .WithTrigger(AppEvents.Inventory.State.Changed)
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
        return PartialView("_InventorySearch", model);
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
        return PartialView("_InventoryTabs", model);
    }

    [HttpGet]
    public async Task<IActionResult> Pagination(int page = 1, int pageSize = 10, string? type = null, string? search = null)
    {
        var query = _context.InventoryItems.AsQueryable();

        if (!string.IsNullOrEmpty(type) && Enum.TryParse<InventoryType>(type, out var parsedType))
        {
            query = query.Where(x => x.Type == parsedType);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(term) || (x.Supplier != null && x.Supplier.ToLower().Contains(term)));
        }

        var items = await PaginatedList<InventoryItem>.CreateAsync(
            query.OrderByDescending(x => x.Id), page, pageSize);
            
        var itemDtos = items.Select(x => new InventoryItemDto
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            Supplier = x.Supplier,
            BaseCost = x.BaseCost,
            ImageUrl = x.ImageUrl,
            Type = x.Type.ToString()
        }).ToList();

        var paginationDto = new InventoryPaginationDto<InventoryItemDto>
        {
            Items = itemDtos,
            PageIndex = items.PageIndex,
            TotalPages = items.TotalPages
        };

        return PartialView("_InventoryPagination", paginationDto);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return SwapView("_CreateModal");
    }

    [HttpPost]
    public async Task<IActionResult> Create(InventoryItem item)
    {
        if (!ModelState.IsValid)
        {
            return SwapResponse()
                .WithView("_CreateModal", item)
                .WithErrorToast("Please fix the errors.")
                .Build();
        }

        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();

        // Use the event system to trigger the update
        // The configuration in InventoryEventConfig will handle the partial refresh
        return SwapEvent(AppEvents.Inventory.Item.Created).Build();
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _context.InventoryItems.FindAsync(id);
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
            Type = item.Type.ToString()
        };

        return SwapView("_EditModal", dto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(InventoryItemDto dto)
    {
        var item = await _context.InventoryItems.FindAsync(dto.Id);
        if (item == null)
        {
            return SwapResponse()
                .WithErrorToast("Item not found.")
                .Build();
        }

        // Update fields
        item.Name = dto.Name;
        item.Description = dto.Description;
        item.Supplier = dto.Supplier;
        item.BaseCost = dto.BaseCost;
        
        if (Enum.TryParse<InventoryType>(dto.Type, out var parsedType))
        {
            item.Type = parsedType;
        }

        await _context.SaveChangesAsync();

        return SwapEvent(AppEvents.Inventory.Item.Updated).Build();
    }

    [HttpGet]
    public async Task<IActionResult> DeleteConfirm(int id)
    {
        var item = await _context.InventoryItems.FindAsync(id);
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

        return SwapView("_DeleteConfirmModal", dto);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.InventoryItems.FindAsync(id);
        if (item == null)
        {
            return SwapResponse()
                .WithErrorToast("Item not found.")
                .Build();
        }

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();

        return SwapEvent(AppEvents.Inventory.Item.Deleted).Build();
    }
}
