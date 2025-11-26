namespace AgencyCardPro.Data.Entities;

public enum InventoryType
{
    Hotel,
    Flight,
    Excursion,
    Transfer,
    Visa,
    Other
}

public class InventoryItem
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public InventoryType Type { get; set; }
    public string? Description { get; set; }
    public string? Supplier { get; set; }
    public decimal BaseCost { get; set; }
    public string? ImageUrl { get; set; }
    
    // Navigation properties
    public ICollection<RateCard> RateCards { get; set; } = new List<RateCard>();
}
