using AgencyCardPro.Data;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Services;

public class DashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardViewModel> GetDashboardDataAsync()
    {
        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var startOfMonth = new DateTime(now.Year, now.Month, 1);
        var startOfLastMonth = startOfMonth.AddMonths(-1);

        // Inventory counts
        var inventoryCounts = await _db.InventoryItems
            .GroupBy(i => i.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        // Rate card stats
        var rateCardStats = await _db.RateCards
            .GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        // Quote stats
        var quoteStats = await _db.Quotes
            .GroupBy(q => q.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        // Quotes this month
        var quotesThisMonth = await _db.Quotes
            .CountAsync(q => q.CreatedAt >= startOfMonth);

        var quotesLastMonth = await _db.Quotes
            .CountAsync(q => q.CreatedAt >= startOfLastMonth && q.CreatedAt < startOfMonth);

        // Rate cards expiring soon (within 30 days)
        var expiringRateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
            .Where(r => r.Status == RateCardStatus.Active && 
                        r.ValidTo.HasValue && 
                        r.ValidTo.Value <= today.AddDays(30) &&
                        r.ValidTo.Value >= today)
            .OrderBy(r => r.ValidTo)
            .Take(5)
            .Select(r => new RateCardAlertDto
            {
                Id = r.Id,
                Name = r.Name,
                InventoryName = r.InventoryItem!.Name,
                ValidTo = r.ValidTo,
                DaysUntilExpiry = r.ValidTo!.Value.DayNumber - today.DayNumber
            })
            .ToListAsync();

        // Expired rate cards still active
        var expiredActiveRateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
            .Where(r => r.Status == RateCardStatus.Active && 
                        r.ValidTo.HasValue && 
                        r.ValidTo.Value < today)
            .OrderBy(r => r.ValidTo)
            .Take(5)
            .Select(r => new RateCardAlertDto
            {
                Id = r.Id,
                Name = r.Name,
                InventoryName = r.InventoryItem!.Name,
                ValidTo = r.ValidTo,
                DaysUntilExpiry = r.ValidTo!.Value.DayNumber - today.DayNumber,
                IsExpired = true
            })
            .ToListAsync();

        // Draft rate cards (need attention)
        var draftRateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
            .Where(r => r.Status == RateCardStatus.Draft)
            .OrderByDescending(r => r.UpdatedAt)
            .Take(5)
            .Select(r => new RateCardAlertDto
            {
                Id = r.Id,
                Name = r.Name,
                InventoryName = r.InventoryItem!.Name,
                UpdatedAt = r.UpdatedAt,
                IsDraft = true
            })
            .ToListAsync();

        // Recent rate cards
        var recentRateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
            .OrderByDescending(r => r.UpdatedAt)
            .Take(5)
            .Select(r => new RecentRateCardDto
            {
                Id = r.Id,
                Name = r.Name,
                InventoryName = r.InventoryItem!.Name,
                InventoryType = r.InventoryItem.Type,
                Status = r.Status,
                UpdatedAt = r.UpdatedAt
            })
            .ToListAsync();

        // Recent quotes
        var recentQuotes = await _db.Quotes
            .OrderByDescending(q => q.UpdatedAt)
            .Take(5)
            .Select(q => new RecentQuoteDto
            {
                Id = q.Id,
                ReferenceNumber = q.ReferenceNumber,
                ClientName = q.ClientName,
                Status = q.Status,
                OutputCurrency = q.OutputCurrency,
                UpdatedAt = q.UpdatedAt
            })
            .ToListAsync();

        // Top hotels by rate cards
        var topHotels = await _db.InventoryItems
            .Where(i => i.Type == InventoryType.Hotel)
            .Select(i => new TopInventoryDto
            {
                Id = i.Id,
                Name = i.Name,
                DestinationName = i.Destination != null ? i.Destination.Name : null,
                Rating = i.Rating,
                ActiveRateCards = i.RateCards.Count(r => r.Status == RateCardStatus.Active),
                TotalRateCards = i.RateCards.Count
            })
            .OrderByDescending(i => i.ActiveRateCards)
            .ThenByDescending(i => i.TotalRateCards)
            .Take(5)
            .ToListAsync();

        // Calculate quote trend
        var quoteTrend = quotesLastMonth > 0 
            ? ((quotesThisMonth - quotesLastMonth) / (decimal)quotesLastMonth) * 100 
            : (quotesThisMonth > 0 ? 100 : 0);

        return new DashboardViewModel
        {
            // Stats
            TotalHotels = inventoryCounts.FirstOrDefault(x => x.Type == InventoryType.Hotel)?.Count ?? 0,
            TotalFlights = inventoryCounts.FirstOrDefault(x => x.Type == InventoryType.Flight)?.Count ?? 0,
            TotalExcursions = inventoryCounts.FirstOrDefault(x => x.Type == InventoryType.Excursion)?.Count ?? 0,
            TotalTransfers = inventoryCounts.FirstOrDefault(x => x.Type == InventoryType.Transfer)?.Count ?? 0,
            TotalVisas = inventoryCounts.FirstOrDefault(x => x.Type == InventoryType.Visa)?.Count ?? 0,
            
            ActiveRateCards = rateCardStats.FirstOrDefault(x => x.Status == RateCardStatus.Active)?.Count ?? 0,
            DraftRateCards = rateCardStats.FirstOrDefault(x => x.Status == RateCardStatus.Draft)?.Count ?? 0,
            ArchivedRateCards = rateCardStats.FirstOrDefault(x => x.Status == RateCardStatus.Archived)?.Count ?? 0,
            
            TotalQuotes = quoteStats.Sum(x => x.Count),
            DraftQuotes = quoteStats.FirstOrDefault(x => x.Status == QuoteStatus.Draft)?.Count ?? 0,
            SentQuotes = quoteStats.FirstOrDefault(x => x.Status == QuoteStatus.Sent)?.Count ?? 0,
            AcceptedQuotes = quoteStats.FirstOrDefault(x => x.Status == QuoteStatus.Accepted)?.Count ?? 0,
            
            QuotesThisMonth = quotesThisMonth,
            QuotesLastMonth = quotesLastMonth,
            QuoteTrendPercentage = quoteTrend,
            
            // Alerts
            ExpiringRateCards = expiringRateCards,
            ExpiredActiveRateCards = expiredActiveRateCards,
            DraftRateCardsNeedingAttention = draftRateCards,
            
            // Recent activity
            RecentRateCards = recentRateCards,
            RecentQuotes = recentQuotes,
            TopHotels = topHotels
        };
    }
}

public class DashboardViewModel
{
    // Inventory Stats
    public int TotalHotels { get; set; }
    public int TotalFlights { get; set; }
    public int TotalExcursions { get; set; }
    public int TotalTransfers { get; set; }
    public int TotalVisas { get; set; }
    public int TotalInventory => TotalHotels + TotalFlights + TotalExcursions + TotalTransfers + TotalVisas;
    
    // Rate Card Stats
    public int ActiveRateCards { get; set; }
    public int DraftRateCards { get; set; }
    public int ArchivedRateCards { get; set; }
    public int TotalRateCards => ActiveRateCards + DraftRateCards + ArchivedRateCards;
    
    // Quote Stats
    public int TotalQuotes { get; set; }
    public int DraftQuotes { get; set; }
    public int SentQuotes { get; set; }
    public int AcceptedQuotes { get; set; }
    
    // Trends
    public int QuotesThisMonth { get; set; }
    public int QuotesLastMonth { get; set; }
    public decimal QuoteTrendPercentage { get; set; }
    public string QuoteTrendDirection => QuoteTrendPercentage >= 0 ? "up" : "down";
    
    // Alerts
    public List<RateCardAlertDto> ExpiringRateCards { get; set; } = new();
    public List<RateCardAlertDto> ExpiredActiveRateCards { get; set; } = new();
    public List<RateCardAlertDto> DraftRateCardsNeedingAttention { get; set; } = new();
    public int TotalAlerts => ExpiringRateCards.Count + ExpiredActiveRateCards.Count + DraftRateCardsNeedingAttention.Count;
    
    // Recent Activity
    public List<RecentRateCardDto> RecentRateCards { get; set; } = new();
    public List<RecentQuoteDto> RecentQuotes { get; set; } = new();
    public List<TopInventoryDto> TopHotels { get; set; } = new();
}

public class RateCardAlertDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string InventoryName { get; set; } = "";
    public DateOnly? ValidTo { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int DaysUntilExpiry { get; set; }
    public bool IsExpired { get; set; }
    public bool IsDraft { get; set; }
    
    public string AlertClass => IsExpired ? "alert-danger" : (DaysUntilExpiry <= 7 ? "alert-warning" : "alert-info");
    public string AlertIcon => IsExpired ? "⚠️" : (IsDraft ? "📝" : "⏰");
}

public class RecentRateCardDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string InventoryName { get; set; } = "";
    public InventoryType InventoryType { get; set; }
    public RateCardStatus Status { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public string TypeIcon => InventoryType switch
    {
        InventoryType.Hotel => "🏨",
        InventoryType.Flight => "✈️",
        InventoryType.Excursion => "🎯",
        InventoryType.Transfer => "🚐",
        InventoryType.Visa => "📄",
        _ => "📋"
    };
    
    public string StatusBadgeClass => Status switch
    {
        RateCardStatus.Active => "badge-success",
        RateCardStatus.Draft => "badge-warning",
        RateCardStatus.Archived => "badge-secondary",
        _ => "badge-secondary"
    };
}

public class RecentQuoteDto
{
    public int Id { get; set; }
    public string ReferenceNumber { get; set; } = "";
    public string ClientName { get; set; } = "";
    public QuoteStatus Status { get; set; }
    public string OutputCurrency { get; set; } = "";
    public DateTime UpdatedAt { get; set; }
    
    public string StatusBadgeClass => Status switch
    {
        QuoteStatus.Draft => "badge-warning",
        QuoteStatus.Sent => "badge-info",
        QuoteStatus.Accepted => "badge-success",
        QuoteStatus.Expired => "badge-secondary",
        _ => "badge-secondary"
    };
}

public class TopInventoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? DestinationName { get; set; }
    public int? Rating { get; set; }
    public int ActiveRateCards { get; set; }
    public int TotalRateCards { get; set; }
    
    public string StarsDisplay => Rating.HasValue ? new string('★', Rating.Value) : "";
}
