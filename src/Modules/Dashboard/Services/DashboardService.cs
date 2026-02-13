using AgencyCardPro.Data;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Email.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Dashboard.Services;

public class DashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Get stats for the main stats cards (rate cards, quotes, inventory counts)
    /// </summary>
    public async Task<DashboardStatsDto> GetStatsAsync()
    {
        var now = DateTime.UtcNow;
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

        // Quotes this month vs last month
        var quotesThisMonth = await _db.Quotes
            .CountAsync(q => q.CreatedAt >= startOfMonth);

        var quotesLastMonth = await _db.Quotes
            .CountAsync(q => q.CreatedAt >= startOfLastMonth && q.CreatedAt < startOfMonth);

        // Calculate trend
        var quoteTrend = quotesLastMonth > 0 
            ? ((quotesThisMonth - quotesLastMonth) / (decimal)quotesLastMonth) * 100 
            : (quotesThisMonth > 0 ? 100 : 0);

        return new DashboardStatsDto
        {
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
            QuoteTrendPercentage = quoteTrend
        };
    }

    /// <summary>
    /// Get alerts for rate cards needing attention (expired, expiring, drafts)
    /// </summary>
    public async Task<List<RateCardAlertDto>> GetAlertsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var alerts = new List<RateCardAlertDto>();

        // Expired rate cards still active
        var expiredActive = await _db.RateCards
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
        alerts.AddRange(expiredActive);

        // Rate cards expiring soon (within 30 days)
        var expiringSoon = await _db.RateCards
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
        alerts.AddRange(expiringSoon);

        // Draft rate cards (need attention)
        var drafts = await _db.RateCards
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
        alerts.AddRange(drafts);

        return alerts;
    }

    /// <summary>
    /// Get recent rate cards
    /// </summary>
    public async Task<List<RecentRateCardDto>> GetRecentRateCardsAsync(int count = 5)
    {
        return await _db.RateCards
            .Include(r => r.InventoryItem)
            .OrderByDescending(r => r.UpdatedAt)
            .Take(count)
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
    }

    /// <summary>
    /// Get recent quotes
    /// </summary>
    public async Task<List<RecentQuoteDto>> GetRecentQuotesAsync(int count = 5)
    {
        return await _db.Quotes
            .OrderByDescending(q => q.UpdatedAt)
            .Take(count)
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
    }

    /// <summary>
    /// Get top hotels by active rate cards
    /// </summary>
    public async Task<List<TopInventoryDto>> GetTopHotelsAsync(int count = 5)
    {
        return await _db.InventoryItems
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
            .Take(count)
            .ToListAsync();
    }

    /// <summary>
    /// Get inventory breakdown counts
    /// </summary>
    public async Task<DashboardInventoryDto> GetInventoryBreakdownAsync()
    {
        var counts = await _db.InventoryItems
            .GroupBy(i => i.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        return new DashboardInventoryDto
        {
            TotalHotels = counts.FirstOrDefault(x => x.Type == InventoryType.Hotel)?.Count ?? 0,
            TotalFlights = counts.FirstOrDefault(x => x.Type == InventoryType.Flight)?.Count ?? 0,
            TotalExcursions = counts.FirstOrDefault(x => x.Type == InventoryType.Excursion)?.Count ?? 0,
            TotalTransfers = counts.FirstOrDefault(x => x.Type == InventoryType.Transfer)?.Count ?? 0,
            TotalVisas = counts.FirstOrDefault(x => x.Type == InventoryType.Visa)?.Count ?? 0
        };
    }

    /// <summary>
    /// Get unified activity feed from multiple sources
    /// </summary>
    public async Task<List<ActivityFeedItemDto>> GetActivityFeedAsync(int count = 10)
    {
        var activities = new List<ActivityFeedItemDto>();
        var cutoff = DateTime.UtcNow.AddDays(-7); // Last 7 days

        // Recent quotes
        var recentQuotes = await _db.Quotes
            .Where(q => q.UpdatedAt >= cutoff)
            .OrderByDescending(q => q.UpdatedAt)
            .Take(count)
            .Select(q => new ActivityFeedItemDto
            {
                Type = ActivityType.Quote,
                Title = q.ReferenceNumber,
                Subtitle = q.ClientName ?? "No client",
                Timestamp = q.UpdatedAt,
                Icon = "📄",
                Status = q.Status.ToString(),
                LinkUrl = $"/Quote/Builder/{q.Id}",
                EntityId = q.Id
            })
            .ToListAsync();
        activities.AddRange(recentQuotes);

        // Recent rate cards
        var recentRateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
            .Where(r => r.UpdatedAt >= cutoff)
            .OrderByDescending(r => r.UpdatedAt)
            .Take(count)
            .Select(r => new ActivityFeedItemDto
            {
                Type = ActivityType.RateCard,
                Title = r.Name,
                Subtitle = r.InventoryItem!.Name,
                Timestamp = r.UpdatedAt,
                Icon = r.InventoryItem.Type == InventoryType.Hotel ? "🏨" : 
                       r.InventoryItem.Type == InventoryType.Flight ? "✈️" :
                       r.InventoryItem.Type == InventoryType.Excursion ? "🎯" :
                       r.InventoryItem.Type == InventoryType.Transfer ? "🚐" : "📄",
                Status = r.Status.ToString(),
                LinkUrl = $"/RateCard/Edit/{r.Id}",
                EntityId = r.Id
            })
            .ToListAsync();
        activities.AddRange(recentRateCards);

        // Recent emails
        var recentEmails = await _db.QuoteEmailLogs
            .Include(e => e.Quote)
            .Where(e => e.SentAt >= cutoff)
            .OrderByDescending(e => e.SentAt)
            .Take(count)
            .Select(e => new ActivityFeedItemDto
            {
                Type = ActivityType.Email,
                Title = $"Email: {e.Quote!.ReferenceNumber}",
                Subtitle = e.ToEmail,
                Timestamp = e.SentAt,
                Icon = "📧",
                Status = e.Status.ToString(),
                LinkUrl = $"/Quote/Builder/{e.QuoteId}",
                EntityId = e.Id
            })
            .ToListAsync();
        activities.AddRange(recentEmails);

        // Recent clients
        var recentClients = await _db.Clients
            .Where(c => c.CreatedAt >= cutoff)
            .OrderByDescending(c => c.CreatedAt)
            .Take(count)
            .Select(c => new ActivityFeedItemDto
            {
                Type = ActivityType.Client,
                Title = c.Name,
                Subtitle = c.Company ?? c.Email ?? "New client",
                Timestamp = c.CreatedAt,
                Icon = "👤",
                Status = "Created",
                LinkUrl = $"/Client",
                EntityId = c.Id
            })
            .ToListAsync();
        activities.AddRange(recentClients);

        // Sort all by timestamp and take top N
        return activities
            .OrderByDescending(a => a.Timestamp)
            .Take(count)
            .ToList();
    }

    /// <summary>
    /// Get client statistics for dashboard
    /// </summary>
    public async Task<ClientStatsDto> GetClientStatsAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1);

        var totalClients = await _db.Clients.CountAsync();
        var newThisMonth = await _db.Clients.CountAsync(c => c.CreatedAt >= startOfMonth);

        // Top client by quotes
        var topClient = await _db.Clients
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Company,
                QuoteCount = c.Quotes.Count
            })
            .OrderByDescending(c => c.QuoteCount)
            .FirstOrDefaultAsync();

        return new ClientStatsDto
        {
            TotalClients = totalClients,
            NewThisMonth = newThisMonth,
            TopClientName = topClient?.Name,
            TopClientCompany = topClient?.Company,
            TopClientQuoteCount = topClient?.QuoteCount ?? 0
        };
    }

    /// <summary>
    /// Get email statistics for dashboard
    /// </summary>
    public async Task<EmailStatsDto> GetEmailStatsAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1);

        var emailsThisMonth = await _db.QuoteEmailLogs
            .Where(e => e.SentAt >= startOfMonth)
            .GroupBy(e => e.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var totalSent = emailsThisMonth.Sum(e => e.Count);
        var successful = emailsThisMonth.FirstOrDefault(e => e.Status == EmailStatus.Sent)?.Count ?? 0;
        var failed = emailsThisMonth.FirstOrDefault(e => e.Status == EmailStatus.Failed)?.Count ?? 0;

        // Recent emails
        var recentEmails = await _db.QuoteEmailLogs
            .Include(e => e.Quote)
            .OrderByDescending(e => e.SentAt)
            .Take(5)
            .Select(e => new RecentEmailDto
            {
                QuoteReference = e.Quote!.ReferenceNumber,
                ToEmail = e.ToEmail,
                Status = e.Status,
                SentAt = e.SentAt
            })
            .ToListAsync();

        return new EmailStatsDto
        {
            EmailsThisMonth = totalSent,
            SuccessfulEmails = successful,
            FailedEmails = failed,
            SuccessRate = totalSent > 0 ? (successful / (decimal)totalSent) * 100 : 0,
            RecentEmails = recentEmails
        };
    }

    /// <summary>
    /// Get system health stats for admins
    /// </summary>
    public async Task<SystemHealthDto> GetSystemHealthAsync()
    {
        var now = DateTime.UtcNow;
        var today = now.Date;

        // Get recent user activity (users with quotes/rate cards updated today)
        var activeUsersToday = await _db.Quotes
            .Where(q => q.UpdatedAt >= today)
            .Select(q => q.ModifiedByUserId ?? q.CreatedByUserId)
            .Union(_db.RateCards
                .Where(r => r.UpdatedAt >= today)
                .Select(r => r.ModifiedByUserId ?? r.CreatedByUserId))
            .Where(u => u != null)
            .Distinct()
            .CountAsync();

        // Database stats
        var totalQuotes = await _db.Quotes.CountAsync();
        var totalRateCards = await _db.RateCards.CountAsync();
        var totalClients = await _db.Clients.CountAsync();

        return new SystemHealthDto
        {
            ActiveUsersToday = activeUsersToday,
            TotalQuotes = totalQuotes,
            TotalRateCards = totalRateCards,
            TotalClients = totalClients,
            LastChecked = now
        };
    }
}

#region DTOs

public class DashboardStatsDto
{
    // Inventory
    public int TotalHotels { get; set; }
    public int TotalFlights { get; set; }
    public int TotalExcursions { get; set; }
    public int TotalTransfers { get; set; }
    public int TotalVisas { get; set; }
    public int TotalInventory => TotalHotels + TotalFlights + TotalExcursions + TotalTransfers + TotalVisas;
    
    // Rate Cards
    public int ActiveRateCards { get; set; }
    public int DraftRateCards { get; set; }
    public int ArchivedRateCards { get; set; }
    
    // Quotes
    public int TotalQuotes { get; set; }
    public int DraftQuotes { get; set; }
    public int SentQuotes { get; set; }
    public int AcceptedQuotes { get; set; }
    
    // Trends
    public int QuotesThisMonth { get; set; }
    public int QuotesLastMonth { get; set; }
    public decimal QuoteTrendPercentage { get; set; }
    public string QuoteTrendDirection => QuoteTrendPercentage >= 0 ? "up" : "down";
    
    // Conversion metrics
    public decimal ConversionRate => SentQuotes + AcceptedQuotes > 0 
        ? (AcceptedQuotes / (decimal)(SentQuotes + AcceptedQuotes)) * 100 
        : 0;
}

public class DashboardInventoryDto
{
    public int TotalHotels { get; set; }
    public int TotalFlights { get; set; }
    public int TotalExcursions { get; set; }
    public int TotalTransfers { get; set; }
    public int TotalVisas { get; set; }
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
    public string? ClientName { get; set; }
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

public enum ActivityType
{
    Quote,
    RateCard,
    Email,
    Client,
    Login
}

public class ActivityFeedItemDto
{
    public ActivityType Type { get; set; }
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public string Icon { get; set; } = "";
    public string Status { get; set; } = "";
    public string LinkUrl { get; set; } = "";
    public int EntityId { get; set; }
    
    public string TimeAgo
    {
        get
        {
            var span = DateTime.UtcNow - Timestamp;
            if (span.TotalMinutes < 1) return "just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m ago";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
            if (span.TotalDays < 7) return $"{(int)span.TotalDays}d ago";
            return Timestamp.ToString("MMM d");
        }
    }
    
    public string StatusBadgeClass => Status switch
    {
        "Draft" => "badge-warning",
        "Active" => "badge-success",
        "Sent" => "badge-info",
        "Accepted" => "badge-success",
        "Failed" => "badge-danger",
        "Created" => "badge-primary",
        _ => "badge-secondary"
    };
}

public class ClientStatsDto
{
    public int TotalClients { get; set; }
    public int NewThisMonth { get; set; }
    public string? TopClientName { get; set; }
    public string? TopClientCompany { get; set; }
    public int TopClientQuoteCount { get; set; }
}

public class EmailStatsDto
{
    public int EmailsThisMonth { get; set; }
    public int SuccessfulEmails { get; set; }
    public int FailedEmails { get; set; }
    public decimal SuccessRate { get; set; }
    public List<RecentEmailDto> RecentEmails { get; set; } = new();
}

public class RecentEmailDto
{
    public string QuoteReference { get; set; } = "";
    public string ToEmail { get; set; } = "";
    public EmailStatus Status { get; set; }
    public DateTime SentAt { get; set; }
    
    public string StatusBadgeClass => Status switch
    {
        EmailStatus.Sent => "badge-success",
        EmailStatus.Failed => "badge-danger",
        EmailStatus.Pending => "badge-warning",
        _ => "badge-secondary"
    };
}

public class SystemHealthDto
{
    public int ActiveUsersToday { get; set; }
    public int TotalQuotes { get; set; }
    public int TotalRateCards { get; set; }
    public int TotalClients { get; set; }
    public DateTime LastChecked { get; set; }
}

#endregion
