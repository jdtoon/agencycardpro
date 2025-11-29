using AgencyCardPro.Data;
using AgencyCardPro.Modules.Inventory.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Inventory.Services;

public interface IInventoryService
{
    Task<InventoryPaginationDto<InventoryItemDto>> GetPaginatedAsync(int page, int pageSize, string? type = null, string? search = null);
    Task<InventoryItem?> GetByIdAsync(int id);
    Task<InventoryItem> CreateAsync(InventoryItem item);
    Task<InventoryItem> UpdateAsync(int id, InventoryItemDto dto);
    Task DeleteAsync(int id);
}

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;

    public InventoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<InventoryPaginationDto<InventoryItemDto>> GetPaginatedAsync(int page, int pageSize, string? type = null, string? search = null)
    {
        var query = _db.InventoryItems.AsQueryable();

        // Parse the type string to enum if provided
        if (!string.IsNullOrEmpty(type) && Enum.TryParse<InventoryType>(type, out var parsedType))
        {
            query = query.Where(x => x.Type == parsedType);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(term) || 
                (x.Supplier != null && x.Supplier.ToLower().Contains(term)));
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
            Type = x.Type.ToString(),
            Rating = x.Rating
        }).ToList();

        return new InventoryPaginationDto<InventoryItemDto>
        {
            Items = itemDtos,
            PageIndex = items.PageIndex,
            TotalPages = items.TotalPages
        };
    }

    public async Task<InventoryItem?> GetByIdAsync(int id)
    {
        return await _db.InventoryItems.FindAsync(id);
    }

    public async Task<InventoryItem> CreateAsync(InventoryItem item)
    {
        _db.InventoryItems.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<InventoryItem> UpdateAsync(int id, InventoryItemDto dto)
    {
        var item = await _db.InventoryItems.FindAsync(id)
            ?? throw new InvalidOperationException($"Inventory item {id} not found");

        item.Name = dto.Name;
        item.Description = dto.Description;
        item.Supplier = dto.Supplier;
        item.BaseCost = dto.BaseCost;
        item.Rating = dto.Rating;
        
        if (Enum.TryParse<InventoryType>(dto.Type, out var parsedType))
        {
            item.Type = parsedType;
        }

        await _db.SaveChangesAsync();
        return item;
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _db.InventoryItems.FindAsync(id)
            ?? throw new InvalidOperationException($"Inventory item {id} not found");

        _db.InventoryItems.Remove(item);
        await _db.SaveChangesAsync();
    }
}
