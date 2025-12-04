using AgencyCardPro.Data;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgencyCardPro.Modules.Quotes.Services;

public interface IQuoteService
{
    Task<List<Quote>> GetAllQuotesAsync();
    Task<QuotePaginationDto> GetPaginatedQuotesAsync(QuoteFilterDto filter, int page = 1);
    Task<Quote?> GetQuoteByIdAsync(int id);
    Task<Quote?> GetQuoteWithDetailsAsync(int id);
    Task<List<RateCardSelectorDto>> GetRateCardsForSelectorAsync(string? type = null, string? destination = null, string? search = null);
    Task<SelectedRateCardsViewModel> GetSelectedRateCardsAsync(List<int> rateCardIds, string groupBy, string? itemOverridesJson = null);
    Task<QuotePdfViewModel> BuildPreviewViewModelAsync(QuoteConfigDto config);
    Task<Quote> SaveQuoteAsync(QuoteConfigDto config, int? quoteId = null, string? referenceNumber = null);
    Task<Quote> UpdateStatusAsync(int id, QuoteStatus status);
    Task DeleteQuoteAsync(int id);
    Task<List<Currency>> GetActiveCurrenciesAsync();
    Task<List<string>> GetDistinctDestinationsAsync();
}

public class QuoteService : IQuoteService
{
    private readonly AppDbContext _db;
    private readonly IQuoteViewModelBuilder _viewModelBuilder;
    private readonly ILogger<QuoteService> _logger;

    public QuoteService(AppDbContext db, IQuoteViewModelBuilder viewModelBuilder, ILogger<QuoteService> logger)
    {
        _db = db;
        _viewModelBuilder = viewModelBuilder;
        _logger = logger;
    }

    public async Task<List<Quote>> GetAllQuotesAsync()
    {
        return await _db.Quotes
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.InventoryItem)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<QuotePaginationDto> GetPaginatedQuotesAsync(QuoteFilterDto filter, int page = 1)
    {
        var query = _db.Quotes
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.InventoryItem)
            .AsQueryable();

        // Filter by status
        if (!string.IsNullOrEmpty(filter.Status) && Enum.TryParse<QuoteStatus>(filter.Status, out var status))
        {
            query = query.Where(q => q.Status == status);
        }

        // Search filter - also search in linked Client's email
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.ToLower();
            query = query.Where(q => 
                q.ReferenceNumber.ToLower().Contains(term) ||
                (q.ClientName != null && q.ClientName.ToLower().Contains(term)) ||
                (q.ClientEmail != null && q.ClientEmail.ToLower().Contains(term)) ||
                (q.Client != null && q.Client.Email != null && q.Client.Email.ToLower().Contains(term)));
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);
        
        // Ensure page is within bounds
        page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

        var items = await query
            .OrderByDescending(q => q.CreatedAt)
            .Skip((page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(q => new QuoteListItemDto
            {
                Id = q.Id,
                ReferenceNumber = q.ReferenceNumber,
                ClientName = q.ClientName,
                // Fall back to Client.Email if Quote.ClientEmail is empty
                ClientEmail = !string.IsNullOrEmpty(q.ClientEmail) ? q.ClientEmail 
                    : (q.Client != null ? q.Client.Email : null),
                Status = q.Status,
                CreatedAt = q.CreatedAt,
                RateCardCount = q.QuoteRateCards.Count,
                FirstRateCardName = q.QuoteRateCards
                    .OrderBy(qrc => qrc.SortOrder)
                    .Select(qrc => qrc.RateCard!.InventoryItem!.Name)
                    .FirstOrDefault(),
                OutputCurrency = q.OutputCurrency
            })
            .ToListAsync();

        return new QuotePaginationDto
        {
            Items = items,
            PageIndex = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        };
    }

    public async Task<Quote?> GetQuoteByIdAsync(int id)
    {
        return await _db.Quotes
            .Include(q => q.QuoteRateCards)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<Quote?> GetQuoteWithDetailsAsync(int id)
    {
        return await _db.Quotes
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.InventoryItem)
                        .ThenInclude(i => i!.Destination)
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.DefaultMealPlan)
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.Seasons)
                        .ThenInclude(s => s.Rates)
                            .ThenInclude(r => r.RoomType)
            .Include(q => q.QuoteRateCards)
                .ThenInclude(qrc => qrc.RateCard)
                    .ThenInclude(rc => rc!.Seasons)
                        .ThenInclude(s => s.Rates)
                            .ThenInclude(r => r.RateCategory)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<List<RateCardSelectorDto>> GetRateCardsForSelectorAsync(string? type = null, string? destination = null, string? search = null)
    {
        var query = _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons)
            .AsQueryable();

        // Filter by type
        if (!string.IsNullOrEmpty(type) && Enum.TryParse<InventoryType>(type, out var inventoryType))
        {
            query = query.Where(r => r.InventoryItem != null && r.InventoryItem.Type == inventoryType);
        }

        // Filter by destination
        if (!string.IsNullOrEmpty(destination))
        {
            query = query.Where(r => r.InventoryItem != null && 
                                     r.InventoryItem.Destination != null && 
                                     r.InventoryItem.Destination.Name == destination);
        }

        // Search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(r => 
                r.Name.ToLower().Contains(term) || 
                (r.InventoryItem != null && r.InventoryItem.Name.ToLower().Contains(term)));
        }

        var rateCards = await query
            .OrderBy(r => r.InventoryItem!.Type)
            .ThenBy(r => r.InventoryItem!.Name)
            .ThenBy(r => r.Name)
            .ToListAsync();

        return rateCards.Select(rc => new RateCardSelectorDto
        {
            Id = rc.Id,
            Name = rc.Name,
            Status = rc.Status,
            InventoryName = rc.InventoryItem?.Name ?? "Unknown",
            InventoryType = rc.InventoryItem?.Type ?? InventoryType.Hotel,
            DestinationName = rc.InventoryItem?.Destination?.Name,
            Rating = rc.InventoryItem?.Rating,
            ContractCurrency = rc.ContractCurrency,
            SeasonCount = rc.Seasons.Count,
            ValidFrom = rc.ValidFrom,
            ValidTo = rc.ValidTo,
            MealPlanName = rc.DefaultMealPlan?.Name
        }).ToList();
    }

    public async Task<SelectedRateCardsViewModel> GetSelectedRateCardsAsync(List<int> rateCardIds, string groupBy, string? itemOverridesJson = null)
    {
        if (!rateCardIds.Any())
        {
            return new SelectedRateCardsViewModel { GroupBy = groupBy };
        }

        // Parse item overrides
        var overrides = new Dictionary<int, ItemOverrideDto>();
        if (!string.IsNullOrWhiteSpace(itemOverridesJson) && itemOverridesJson != "{}")
        {
            try
            {
                overrides = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, ItemOverrideDto>>(itemOverridesJson) 
                            ?? new Dictionary<int, ItemOverrideDto>();
            }
            catch (System.Text.Json.JsonException)
            {
                // Invalid JSON format - log and continue with empty overrides
                // This can happen if the stored JSON was corrupted
                _logger.LogWarning("Failed to parse item overrides JSON, using empty overrides");
            }
        }

        var rateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Where(r => rateCardIds.Contains(r.Id))
            .ToListAsync();

        // Order by the list order (user's sort order)
        var orderedItems = rateCardIds
            .Select((id, index) => new { Id = id, SortOrder = index })
            .Join(rateCards, x => x.Id, rc => rc.Id, (x, rc) => new SelectedRateCardItemDto
            {
                Id = rc.Id,
                Name = rc.InventoryItem?.Name ?? rc.Name,
                Type = rc.InventoryItem?.Type ?? InventoryType.Hotel,
                Destination = rc.InventoryItem?.Destination?.Name,
                ContractCurrency = rc.ContractCurrency,
                SortOrder = x.SortOrder,
                HasOverride = overrides.ContainsKey(rc.Id) && overrides[rc.Id].HasAnyOverride
            })
            .OrderBy(x => x.SortOrder)
            .ToList();

        return new SelectedRateCardsViewModel
        {
            Items = orderedItems,
            GroupBy = groupBy
        };
    }

    public async Task<QuotePdfViewModel> BuildPreviewViewModelAsync(QuoteConfigDto config)
    {
        return await _viewModelBuilder.BuildAsync(config);
    }

    public async Task<Quote> SaveQuoteAsync(QuoteConfigDto config, int? quoteId = null, string? referenceNumber = null)
    {
        Quote quote;
        
        if (quoteId.HasValue)
        {
            // Update existing quote
            quote = await _db.Quotes
                .Include(q => q.QuoteRateCards)
                .FirstOrDefaultAsync(q => q.Id == quoteId)
                ?? throw new InvalidOperationException($"Quote {quoteId} not found");
            
            // Clear existing rate cards
            _db.QuoteRateCards.RemoveRange(quote.QuoteRateCards);
        }
        else
        {
            // Create new quote - referenceNumber should be provided by controller
            // Fall back to legacy random generation if not (shouldn't happen)
            #pragma warning disable CS0618
            quote = new Quote
            {
                ReferenceNumber = referenceNumber ?? Quote.GenerateReference(),
                ClientName = config.ClientName ?? "Client"
            };
            #pragma warning restore CS0618
            _db.Quotes.Add(quote);
        }

        // Update quote properties
        quote.ClientId = config.ClientId;
        quote.ClientName = config.ClientName ?? "Client";
        quote.ClientEmail = config.ClientEmail;
        quote.ClientPhone = config.ClientPhone;
        quote.ValidUntil = config.ValidUntil;
        quote.OutputCurrency = config.OutputCurrency;
        quote.MarkupPercentage = config.MarkupPercentage;
        quote.TemplateLayout = config.TemplateLayout;
        quote.GroupBy = config.GroupBy;
        quote.ShowImages = config.ShowImages;
        quote.ShowMealPlan = config.ShowMealPlan;
        quote.ShowFooter = config.ShowFooter;
        quote.ShowRoomDescriptions = config.ShowRoomDescriptions;
        quote.Notes = config.Notes;
        quote.InternalNotes = config.InternalNotes;
        quote.TravelStartDate = config.TravelStartDate;
        quote.TravelEndDate = config.TravelEndDate;
        quote.FilterByTravelDates = config.FilterByTravelDates;
        quote.ItemOverrides = config.ItemOverrides;
        quote.UpdatedAt = DateTime.UtcNow;

        // Add selected rate cards
        var sortOrder = 0;
        foreach (var rateCardId in config.RateCardIds)
        {
            quote.QuoteRateCards.Add(new QuoteRateCard
            {
                RateCardId = rateCardId,
                SortOrder = sortOrder++
            });
        }

        await _db.SaveChangesAsync();
        return quote;
    }

    public async Task DeleteQuoteAsync(int id)
    {
        var quote = await _db.Quotes.FindAsync(id)
            ?? throw new InvalidOperationException($"Quote {id} not found");
        
        _db.Quotes.Remove(quote);
        await _db.SaveChangesAsync();
    }

    public async Task<Quote> UpdateStatusAsync(int id, QuoteStatus status)
    {
        var quote = await _db.Quotes.FindAsync(id)
            ?? throw new InvalidOperationException($"Quote {id} not found");
        
        quote.Status = status;
        quote.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        
        return quote;
    }

    public async Task<List<Currency>> GetActiveCurrenciesAsync()
    {
        return await _db.Currencies
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();
    }

    public async Task<List<string>> GetDistinctDestinationsAsync()
    {
        return await _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Where(r => r.InventoryItem != null && 
                       r.InventoryItem.Destination != null &&
                       !string.IsNullOrEmpty(r.InventoryItem.Destination.Name))
            .Select(r => r.InventoryItem!.Destination!.Name)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync();
    }
}
