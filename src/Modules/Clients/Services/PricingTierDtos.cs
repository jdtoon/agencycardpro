namespace AgencyCardPro.Modules.Clients.Services;

/// <summary>
/// DTO for pricing tier list display.
/// </summary>
public class PricingTierListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal DefaultMarkupPercentage { get; set; }
    public bool IsActive { get; set; }
    public int ClientCount { get; set; }
}

/// <summary>
/// DTO for creating/editing a pricing tier.
/// </summary>
public class PricingTierFormDto
{
    public int? Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal DefaultMarkupPercentage { get; set; } = 10m;
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; } = 0;
}

/// <summary>
/// Simple DTO for dropdown selection.
/// </summary>
public class PricingTierSelectDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal DefaultMarkupPercentage { get; set; }
}
