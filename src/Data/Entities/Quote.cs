namespace AgencyCardPro.Data.Entities;

public class Quote
{
    public int Id { get; set; }
    public required string ClientName { get; set; }
    public string? ClientEmail { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Currency { get; set; } = "USD";
    public decimal MarkupPercentage { get; set; } = 10m;
    
    // Display Options
    public bool ShowImages { get; set; } = true;
    public bool ShowMealPlan { get; set; } = true;
    public bool ShowFooter { get; set; } = true;
    public string TemplateLayout { get; set; } = "grid"; // "grid" or "list"

    // Navigation properties
    public ICollection<QuoteLineItem> LineItems { get; set; } = new List<QuoteLineItem>();
    
    public decimal TotalAmount => LineItems.Sum(x => x.Price);
}

public class QuoteLineItem
{
    public int Id { get; set; }
    public int QuoteId { get; set; }
    public int? InventoryItemId { get; set; }
    
    public required string Description { get; set; }
    public int Quantity { get; set; } = 1;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    
    public decimal UnitCost { get; set; }
    public decimal Price { get; set; } // Final price after markup
    
    // Navigation properties
    public Quote? Quote { get; set; }
    public InventoryItem? InventoryItem { get; set; }
}
