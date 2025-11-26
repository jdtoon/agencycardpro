using AgencyCardPro.Data.Entities;

namespace AgencyCardPro.Models;

public class InventoryFilterModel
{
    public InventoryType? Type { get; set; }
    public string? Search { get; set; }
    public int PageSize { get; set; } = 10;
}
