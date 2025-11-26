namespace AgencyCardPro.Data.Entities;

public class Destination
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Country { get; set; }
    public string? CoverImageUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public ICollection<InventoryItem> InventoryItems { get; set; } = new List<InventoryItem>();
}
