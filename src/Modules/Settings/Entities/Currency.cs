namespace AgencyCardPro.Modules.Settings.Entities;

public class Currency
{
    public int Id { get; set; }
    public required string Code { get; set; }           // ISO 4217: USD, EUR, SAR, etc.
    public required string Name { get; set; }           // "US Dollar", "Euro", etc.
    public string? Symbol { get; set; }                 // "$", "€", "﷼"
    public decimal ExchangeRate { get; set; } = 1m;     // Rate relative to base currency
    public decimal DefaultMarkup { get; set; }          // Default markup percentage for this currency
    public RoundingRule RoundingRule { get; set; } = RoundingRule.None;
    public bool IsBaseCurrency { get; set; }            // Only one can be true
    public bool IsActive { get; set; } = true;
    public DateTime? LastApiUpdate { get; set; }        // When rate was last fetched from API
    public DateTime? LastManualUpdate { get; set; }     // When rate was last manually edited
}

public enum RoundingRule
{
    None,       // No rounding
    Nearest1,   // Round to nearest 1
    Nearest5,   // Round to nearest 5
    Nearest10,  // Round to nearest 10
    Nearest50,  // Round to nearest 50
    Nearest100, // Round to nearest 100
    Up1,        // Always round up to nearest 1
    Up5,        // Always round up to nearest 5
    Up10,       // Always round up to nearest 10
    Up100       // Always round up to nearest 100
}
