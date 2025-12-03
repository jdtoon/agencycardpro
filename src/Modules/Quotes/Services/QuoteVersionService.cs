using System.Text.Json;
using AgencyCardPro.Data;
using AgencyCardPro.Modules.Quotes.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Quotes.Services;

public interface IQuoteVersionService
{
    /// <summary>
    /// Creates a new version snapshot for a quote.
    /// </summary>
    Task<QuoteVersion> CreateVersionAsync(int quoteId, QuoteConfigDto config, string? versionNotes = null);
    
    /// <summary>
    /// Gets the version history for a quote.
    /// </summary>
    Task<QuoteVersionHistoryViewModel> GetVersionHistoryAsync(int quoteId);
    
    /// <summary>
    /// Gets a specific version by ID.
    /// </summary>
    Task<QuoteVersionDetailDto?> GetVersionDetailAsync(int versionId);
    
    /// <summary>
    /// Gets the latest version number for a quote.
    /// </summary>
    Task<int> GetLatestVersionNumberAsync(int quoteId);
    
    /// <summary>
    /// Compares two versions and returns the diff.
    /// </summary>
    Task<QuoteVersionDiffDto> CompareVersionsAsync(int olderVersionId, int newerVersionId);
    
    /// <summary>
    /// Restores a quote to a previous version (creates a new version with old config).
    /// </summary>
    Task<Quote> RestoreVersionAsync(int quoteId, int versionId, string? restoreNotes = null);
    
    /// <summary>
    /// Gets the config DTO from a version snapshot.
    /// </summary>
    Task<QuoteConfigDto?> GetVersionConfigAsync(int versionId);
}

public class QuoteVersionService : IQuoteVersionService
{
    private readonly AppDbContext _db;
    private readonly IQuoteService _quoteService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private static readonly JsonSerializerOptions _jsonOptions = new() 
    { 
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public QuoteVersionService(
        AppDbContext db, 
        IQuoteService quoteService,
        IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _quoteService = quoteService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<QuoteVersion> CreateVersionAsync(int quoteId, QuoteConfigDto config, string? versionNotes = null)
    {
        var quote = await _db.Quotes.FindAsync(quoteId)
            ?? throw new InvalidOperationException($"Quote {quoteId} not found");

        var latestVersionNumber = await GetLatestVersionNumberAsync(quoteId);
        var userId = _httpContextAccessor.HttpContext?.User?
            .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var version = new QuoteVersion
        {
            QuoteId = quoteId,
            VersionNumber = latestVersionNumber + 1,
            VersionNotes = versionNotes,
            ConfigSnapshot = JsonSerializer.Serialize(config, _jsonOptions),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        _db.QuoteVersions.Add(version);
        await _db.SaveChangesAsync();

        return version;
    }

    public async Task<QuoteVersionHistoryViewModel> GetVersionHistoryAsync(int quoteId)
    {
        var quote = await _db.Quotes.FindAsync(quoteId)
            ?? throw new InvalidOperationException($"Quote {quoteId} not found");

        var versions = await _db.QuoteVersions
            .Include(v => v.CreatedBy)
            .Where(v => v.QuoteId == quoteId)
            .OrderByDescending(v => v.VersionNumber)
            .ToListAsync();

        var latestVersionNumber = versions.FirstOrDefault()?.VersionNumber ?? 0;

        var versionDtos = versions.Select(v =>
        {
            var config = DeserializeConfig(v.ConfigSnapshot);
            return new QuoteVersionListItemDto
            {
                Id = v.Id,
                VersionNumber = v.VersionNumber,
                VersionNotes = v.VersionNotes,
                CreatedAt = v.CreatedAt,
                CreatedByName = v.CreatedBy?.UserName ?? v.CreatedBy?.Email ?? "Unknown",
                IsCurrent = v.VersionNumber == latestVersionNumber,
                RateCardCount = config?.RateCardIds.Count ?? 0
            };
        }).ToList();

        return new QuoteVersionHistoryViewModel
        {
            QuoteId = quoteId,
            ReferenceNumber = quote.ReferenceNumber,
            Versions = versionDtos,
            CurrentVersionNumber = latestVersionNumber
        };
    }

    public async Task<QuoteVersionDetailDto?> GetVersionDetailAsync(int versionId)
    {
        var version = await _db.QuoteVersions
            .Include(v => v.CreatedBy)
            .FirstOrDefaultAsync(v => v.Id == versionId);

        if (version == null) return null;

        return new QuoteVersionDetailDto
        {
            Id = version.Id,
            VersionNumber = version.VersionNumber,
            VersionNotes = version.VersionNotes,
            CreatedAt = version.CreatedAt,
            CreatedByName = version.CreatedBy?.UserName ?? version.CreatedBy?.Email ?? "Unknown",
            Config = DeserializeConfig(version.ConfigSnapshot)
        };
    }

    public async Task<int> GetLatestVersionNumberAsync(int quoteId)
    {
        return await _db.QuoteVersions
            .Where(v => v.QuoteId == quoteId)
            .MaxAsync(v => (int?)v.VersionNumber) ?? 0;
    }

    public async Task<QuoteVersionDiffDto> CompareVersionsAsync(int olderVersionId, int newerVersionId)
    {
        var olderVersion = await GetVersionDetailAsync(olderVersionId);
        var newerVersion = await GetVersionDetailAsync(newerVersionId);

        if (olderVersion == null || newerVersion == null)
            throw new InvalidOperationException("One or both versions not found");

        var quote = await _db.Quotes.FindAsync(
            await _db.QuoteVersions.Where(v => v.Id == olderVersionId).Select(v => v.QuoteId).FirstAsync());

        var diff = new QuoteVersionDiffDto
        {
            QuoteId = quote?.Id ?? 0,
            ReferenceNumber = quote?.ReferenceNumber ?? "",
            OlderVersion = olderVersion,
            NewerVersion = newerVersion,
            Changes = ComputeDiff(olderVersion.Config, newerVersion.Config)
        };

        return diff;
    }

    public async Task<Quote> RestoreVersionAsync(int quoteId, int versionId, string? restoreNotes = null)
    {
        var version = await _db.QuoteVersions.FindAsync(versionId)
            ?? throw new InvalidOperationException($"Version {versionId} not found");

        if (version.QuoteId != quoteId)
            throw new InvalidOperationException("Version does not belong to this quote");

        var config = DeserializeConfig(version.ConfigSnapshot)
            ?? throw new InvalidOperationException("Could not deserialize version config");

        // Save with the restored config - this will create a new version
        var restoredNotes = string.IsNullOrEmpty(restoreNotes) 
            ? $"Restored from v{version.VersionNumber}" 
            : restoreNotes;

        // First save the quote with restored config
        var quote = await _quoteService.SaveQuoteAsync(config, quoteId);

        // Then create a version with the restore notes
        await CreateVersionAsync(quoteId, config, restoredNotes);

        return quote;
    }

    public async Task<QuoteConfigDto?> GetVersionConfigAsync(int versionId)
    {
        var version = await _db.QuoteVersions.FindAsync(versionId);
        if (version == null) return null;

        return DeserializeConfig(version.ConfigSnapshot);
    }

    private static QuoteConfigDto? DeserializeConfig(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "{}")
            return null;

        try
        {
            return JsonSerializer.Deserialize<QuoteConfigDto>(json, _jsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private static List<DiffItemDto> ComputeDiff(QuoteConfigDto? older, QuoteConfigDto? newer)
    {
        var changes = new List<DiffItemDto>();

        if (older == null && newer == null) return changes;
        if (older == null)
        {
            // All fields are new
            return new List<DiffItemDto>
            {
                new() { Category = "Content", FieldName = "Configuration", NewValue = "Created", ChangeType = DiffChangeType.Added }
            };
        }
        if (newer == null)
        {
            return new List<DiffItemDto>
            {
                new() { Category = "Content", FieldName = "Configuration", OldValue = "Existed", ChangeType = DiffChangeType.Removed }
            };
        }

        // Client fields
        CompareField(changes, "Client", "Client Name", older.ClientName, newer.ClientName);
        CompareField(changes, "Client", "Client Email", older.ClientEmail, newer.ClientEmail);
        CompareField(changes, "Client", "Client Phone", older.ClientPhone, newer.ClientPhone);
        CompareField(changes, "Client", "Client ID", older.ClientId?.ToString(), newer.ClientId?.ToString());

        // Pricing fields
        CompareField(changes, "Pricing", "Output Currency", older.OutputCurrency, newer.OutputCurrency);
        CompareField(changes, "Pricing", "Markup %", older.MarkupPercentage.ToString("F2"), newer.MarkupPercentage.ToString("F2"));

        // Display fields
        CompareField(changes, "Display", "Template Layout", older.TemplateLayout, newer.TemplateLayout);
        CompareField(changes, "Display", "Group By", older.GroupBy, newer.GroupBy);
        CompareField(changes, "Display", "Show Images", older.ShowImages.ToString(), newer.ShowImages.ToString());
        CompareField(changes, "Display", "Show Meal Plan", older.ShowMealPlan.ToString(), newer.ShowMealPlan.ToString());
        CompareField(changes, "Display", "Show Footer", older.ShowFooter.ToString(), newer.ShowFooter.ToString());
        CompareField(changes, "Display", "Show Room Descriptions", older.ShowRoomDescriptions.ToString(), newer.ShowRoomDescriptions.ToString());

        // Content fields
        CompareField(changes, "Content", "Notes", older.Notes, newer.Notes);
        CompareField(changes, "Content", "Internal Notes", older.InternalNotes, newer.InternalNotes);
        CompareField(changes, "Content", "Valid Until", older.ValidUntil?.ToString("yyyy-MM-dd"), newer.ValidUntil?.ToString("yyyy-MM-dd"));

        // Travel dates
        CompareField(changes, "Travel", "Travel Start Date", older.TravelStartDate?.ToString("yyyy-MM-dd"), newer.TravelStartDate?.ToString("yyyy-MM-dd"));
        CompareField(changes, "Travel", "Travel End Date", older.TravelEndDate?.ToString("yyyy-MM-dd"), newer.TravelEndDate?.ToString("yyyy-MM-dd"));
        CompareField(changes, "Travel", "Filter By Travel Dates", older.FilterByTravelDates.ToString(), newer.FilterByTravelDates.ToString());

        // Rate cards
        var oldRateCards = string.Join(", ", older.RateCardIds.OrderBy(x => x));
        var newRateCards = string.Join(", ", newer.RateCardIds.OrderBy(x => x));
        if (oldRateCards != newRateCards)
        {
            // Find added and removed
            var added = newer.RateCardIds.Except(older.RateCardIds).ToList();
            var removed = older.RateCardIds.Except(newer.RateCardIds).ToList();
            var reordered = older.RateCardIds.SequenceEqual(newer.RateCardIds) == false 
                            && !added.Any() && !removed.Any();

            if (added.Any())
            {
                changes.Add(new DiffItemDto
                {
                    Category = "RateCards",
                    FieldName = "Rate Cards Added",
                    NewValue = $"{added.Count} rate card(s)",
                    ChangeType = DiffChangeType.Added
                });
            }

            if (removed.Any())
            {
                changes.Add(new DiffItemDto
                {
                    Category = "RateCards",
                    FieldName = "Rate Cards Removed",
                    OldValue = $"{removed.Count} rate card(s)",
                    ChangeType = DiffChangeType.Removed
                });
            }

            if (reordered)
            {
                changes.Add(new DiffItemDto
                {
                    Category = "RateCards",
                    FieldName = "Rate Card Order",
                    OldValue = "Previous order",
                    NewValue = "Reordered",
                    ChangeType = DiffChangeType.Modified
                });
            }
        }

        // Item overrides (simplified)
        if (older.ItemOverrides != newer.ItemOverrides)
        {
            changes.Add(new DiffItemDto
            {
                Category = "RateCards",
                FieldName = "Item Customizations",
                OldValue = string.IsNullOrEmpty(older.ItemOverrides) || older.ItemOverrides == "{}" ? "None" : "Custom",
                NewValue = string.IsNullOrEmpty(newer.ItemOverrides) || newer.ItemOverrides == "{}" ? "None" : "Custom",
                ChangeType = DiffChangeType.Modified
            });
        }

        return changes;
    }

    private static void CompareField(List<DiffItemDto> changes, string category, string fieldName, string? oldValue, string? newValue)
    {
        var oldNormalized = string.IsNullOrWhiteSpace(oldValue) ? null : oldValue;
        var newNormalized = string.IsNullOrWhiteSpace(newValue) ? null : newValue;

        if (oldNormalized == newNormalized) return;

        var changeType = (oldNormalized, newNormalized) switch
        {
            (null, not null) => DiffChangeType.Added,
            (not null, null) => DiffChangeType.Removed,
            _ => DiffChangeType.Modified
        };

        changes.Add(new DiffItemDto
        {
            Category = category,
            FieldName = fieldName,
            OldValue = oldNormalized,
            NewValue = newNormalized,
            ChangeType = changeType
        });
    }
}
