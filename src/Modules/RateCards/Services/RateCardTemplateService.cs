using AgencyCardPro.Data;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AgencyCardPro.Modules.RateCards.Services;

public interface IRateCardTemplateService
{
    Task<List<RateCardTemplate>> GetTemplatesForTypeAsync(InventoryType type);
    Task<List<RateCardTemplate>> GetAllTemplatesAsync();
    Task<RateCardTemplate?> GetByIdAsync(int id);
    Task<List<TemplateSeasonDefinition>> GetSeasonsFromTemplateAsync(int templateId, int year);
    Task<RateCardTemplate> CreateFromRateCardAsync(int rateCardId, string name, string? description);
    Task DeleteAsync(int id);
}

public class RateCardTemplateService : IRateCardTemplateService
{
    private readonly AppDbContext _db;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public RateCardTemplateService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<RateCardTemplate>> GetTemplatesForTypeAsync(InventoryType type)
    {
        return await _db.RateCardTemplates
            .Where(t => t.ForType == type)
            .OrderByDescending(t => t.IsSystem)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<List<RateCardTemplate>> GetAllTemplatesAsync()
    {
        return await _db.RateCardTemplates
            .OrderByDescending(t => t.IsSystem)
            .ThenBy(t => t.ForType)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<RateCardTemplate?> GetByIdAsync(int id)
    {
        return await _db.RateCardTemplates.FindAsync(id);
    }

    /// <summary>
    /// Gets season definitions from a template, applying them to the specified year.
    /// For date-based templates, calculates actual dates based on month/day patterns.
    /// </summary>
    public async Task<List<TemplateSeasonDefinition>> GetSeasonsFromTemplateAsync(int templateId, int year)
    {
        var template = await GetByIdAsync(templateId);
        if (template == null)
            return new List<TemplateSeasonDefinition>();

        var definitions = JsonSerializer.Deserialize<List<TemplateSeasonDefinition>>(
            template.SeasonsJson, _jsonOptions) ?? new List<TemplateSeasonDefinition>();

        // For hotel templates with month/day patterns, we need to calculate actual dates
        // The caller will use these to create RateSeason entities
        return definitions.OrderBy(d => d.SortOrder).ToList();
    }

    /// <summary>
    /// Creates a reusable template from an existing rate card's season structure.
    /// </summary>
    public async Task<RateCardTemplate> CreateFromRateCardAsync(int rateCardId, string name, string? description)
    {
        var rateCard = await _db.RateCards
            .Include(r => r.InventoryItem)
            .Include(r => r.Seasons)
            .FirstOrDefaultAsync(r => r.Id == rateCardId)
            ?? throw new InvalidOperationException($"Rate card {rateCardId} not found");

        // Convert seasons to template definitions
        var seasonDefs = rateCard.Seasons
            .OrderBy(s => s.SortOrder)
            .Select(s => new TemplateSeasonDefinition
            {
                Name = s.Name,
                MonthStart = s.StartDate.Month,
                DayStart = s.StartDate.Day,
                MonthEnd = s.EndDate.Month,
                DayEnd = s.EndDate.Day,
                SortOrder = s.SortOrder,
                IsBlackout = s.IsBlackout,
                Notes = s.Notes
            })
            .ToList();

        var template = new RateCardTemplate
        {
            Name = name,
            ForType = rateCard.InventoryItem?.Type ?? InventoryType.Hotel,
            Description = description,
            SeasonsJson = JsonSerializer.Serialize(seasonDefs, _jsonOptions),
            IsSystem = false,
            CreatedAt = DateTime.UtcNow
        };

        _db.RateCardTemplates.Add(template);
        await _db.SaveChangesAsync();

        return template;
    }

    public async Task DeleteAsync(int id)
    {
        var template = await _db.RateCardTemplates.FindAsync(id);
        if (template != null && !template.IsSystem)
        {
            _db.RateCardTemplates.Remove(template);
            await _db.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Applies a template to create seasons for a rate card.
    /// </summary>
    public static List<RateSeason> ApplyTemplateToYear(
        List<TemplateSeasonDefinition> definitions,
        int rateCardId,
        int year)
    {
        var seasons = new List<RateSeason>();
        var sortOrder = 0;

        foreach (var def in definitions.OrderBy(d => d.SortOrder))
        {
            sortOrder++;
            
            DateOnly startDate;
            DateOnly endDate;

            if (def.MonthStart.HasValue && def.DayStart.HasValue &&
                def.MonthEnd.HasValue && def.DayEnd.HasValue)
            {
                // Date-based season (typical for hotels)
                var startYear = year;
                var endYear = year;
                
                // Handle seasons that cross year boundary (e.g., Dec 15 - Jan 15)
                if (def.MonthEnd < def.MonthStart || 
                    (def.MonthEnd == def.MonthStart && def.DayEnd < def.DayStart))
                {
                    endYear = year + 1;
                }

                startDate = new DateOnly(startYear, def.MonthStart.Value, 
                    Math.Min(def.DayStart.Value, DateTime.DaysInMonth(startYear, def.MonthStart.Value)));
                endDate = new DateOnly(endYear, def.MonthEnd.Value, 
                    Math.Min(def.DayEnd.Value, DateTime.DaysInMonth(endYear, def.MonthEnd.Value)));
            }
            else
            {
                // Non-date-based (flights, transfers, etc.) - use full year
                startDate = new DateOnly(year, 1, 1);
                endDate = new DateOnly(year, 12, 31);
            }

            seasons.Add(new RateSeason
            {
                RateCardId = rateCardId,
                Name = def.Name,
                StartDate = startDate,
                EndDate = endDate,
                SortOrder = sortOrder,
                IsBlackout = def.IsBlackout,
                Notes = def.Notes
            });
        }

        return seasons;
    }
}
