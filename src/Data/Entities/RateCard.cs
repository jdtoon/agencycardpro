namespace AgencyCardPro.Data.Entities;

public class RateCard
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int InventoryItemId { get; set; }
    public required string Currency { get; set; }
    
    // Navigation properties
    public InventoryItem? InventoryItem { get; set; }
    public ICollection<RateSeason> Seasons { get; set; } = new List<RateSeason>();
}

public class RateSeason
{
    public int Id { get; set; }
    public int RateCardId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    
    // Navigation properties
    public RateCard? RateCard { get; set; }
    public ICollection<RoomRate> Rates { get; set; } = new List<RoomRate>();
}

public class RoomRate
{
    public int Id { get; set; }
    public int RateSeasonId { get; set; }
    public required string RoomType { get; set; }
    public decimal Price { get; set; }
    
    // Navigation properties
    public RateSeason? Season { get; set; }
}
