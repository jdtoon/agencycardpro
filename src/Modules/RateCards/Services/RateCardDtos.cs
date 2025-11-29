using AgencyCardPro.Modules.RateCards.Entities;

namespace AgencyCardPro.Modules.RateCards.Services;

public class RateCardFilterDto
{
    public string? Type { get; set; }
    public int? ItemId { get; set; }
    public RateCardStatus? Status { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}
