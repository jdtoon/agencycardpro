namespace AgencyCardPro.Modules.Inventory.Services;

public class InventoryItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Supplier { get; set; }
    public decimal BaseCost { get; set; }
    public string? ImageUrl { get; set; }
    public string Type { get; set; } = string.Empty;
    public int? Rating { get; set; }  // 1-5 stars for hotels
}

public class InventoryFilterDto
{
    public string? Type { get; set; }
    public string? Search { get; set; }
    public int PageSize { get; set; } = 10;
}

public class InventoryPaginationDto<T>
{
    public List<T> Items { get; set; } = new();
    public int PageIndex { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
}
