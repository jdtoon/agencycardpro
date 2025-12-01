using AgencyCardPro.Data;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AgencyCardPro.Modules.RateCards.Services;

#region Export/Import DTOs

/// <summary>
/// Root object for rate card export file.
/// </summary>
public class RateCardExportFile
{
    public string ExportVersion { get; set; } = "1.0";
    public DateTime ExportedAt { get; set; } = DateTime.UtcNow;
    public string? ExportedBy { get; set; }
    public List<RateCardExportDto> RateCards { get; set; } = new();
}

/// <summary>
/// Complete rate card export structure including inventory item data.
/// </summary>
public class RateCardExportDto
{
    // Inventory Item (embedded for portability)
    public InventoryItemExportDto InventoryItem { get; set; } = new();
    
    // Rate Card Properties
    public string Name { get; set; } = string.Empty;
    public string ContractCurrency { get; set; } = "USD";
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public string? Notes { get; set; }
    public string? MealPlanCode { get; set; }
    
    // Seasons
    public List<SeasonExportDto> Seasons { get; set; } = new();
}

public class InventoryItemExportDto
{
    public string Name { get; set; } = string.Empty;
    public InventoryType Type { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public int? Rating { get; set; }
    public decimal? BaseCost { get; set; }
    public string? ImageUrl { get; set; }
    public string? DestinationName { get; set; }
    public string? DestinationCountryCode { get; set; }
}

public class SeasonExportDto
{
    public string Name { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int SortOrder { get; set; }
    public bool IsBlackout { get; set; }
    public string? Notes { get; set; }
    public List<RateExportDto> Rates { get; set; } = new();
}

public class RateExportDto
{
    // For Hotels
    public string? RoomTypeCode { get; set; }
    
    // For Non-Hotels
    public string? CategoryCode { get; set; }
    
    // Pricing
    public decimal WeekdayRate { get; set; }
    public decimal? WeekendRate { get; set; }
    public bool IsIncluded { get; set; } = true;
    
    // Optional meal plan override
    public string? MealPlanCode { get; set; }
}

#region Import DTOs

/// <summary>
/// Result of import validation showing what will be created/skipped.
/// </summary>
public class ImportPreviewDto
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
    public List<ImportPreviewItemDto> Items { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public int TotalRateCards => Items.Count;
    public int NewItems => Items.Count(x => !x.IsDuplicate);
    public int Duplicates => Items.Count(x => x.IsDuplicate);
}

public class ImportPreviewItemDto
{
    public string RateCardName { get; set; } = string.Empty;
    public string InventoryItemName { get; set; } = string.Empty;
    public InventoryType InventoryType { get; set; }
    public int SeasonCount { get; set; }
    public bool IsDuplicate { get; set; }
    public int? ExistingRateCardId { get; set; }
    public string? DuplicateAction { get; set; } // "skip", "rename", "replace"
}

public class ImportResultDto
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public int ImportedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<string> Messages { get; set; } = new();
}

#endregion

#endregion

public interface IRateCardExportService
{
    // Export operations
    Task<RateCardExportFile> ExportSingleAsync(int id, string? exportedBy = null);
    Task<RateCardExportFile> ExportBulkAsync(List<int> ids, string? exportedBy = null);
    Task<RateCardExportFile> ExportAllAsync(string? exportedBy = null);
    
    // Import operations
    Task<ImportPreviewDto> ValidateImportAsync(RateCardExportFile file);
    Task<ImportResultDto> ExecuteImportAsync(RateCardExportFile file, Dictionary<int, string>? duplicateActions = null);
    
    // Duplicate with date shift
    Task<RateCard> DuplicateWithDateShiftAsync(int id, int monthsToShift);
}

public class RateCardExportService : IRateCardExportService
{
    private readonly AppDbContext _db;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public RateCardExportService(AppDbContext db)
    {
        _db = db;
    }

    #region Export Operations

    public async Task<RateCardExportFile> ExportSingleAsync(int id, string? exportedBy = null)
    {
        var rateCard = await GetRateCardForExportAsync(id)
            ?? throw new InvalidOperationException($"Rate card {id} not found");

        return new RateCardExportFile
        {
            ExportedAt = DateTime.UtcNow,
            ExportedBy = exportedBy,
            RateCards = new List<RateCardExportDto> { MapToExportDto(rateCard) }
        };
    }

    public async Task<RateCardExportFile> ExportBulkAsync(List<int> ids, string? exportedBy = null)
    {
        var rateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RoomType)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RateCategory)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.MealPlan)
            .Where(r => ids.Contains(r.Id))
            .ToListAsync();

        return new RateCardExportFile
        {
            ExportedAt = DateTime.UtcNow,
            ExportedBy = exportedBy,
            RateCards = rateCards.Select(MapToExportDto).ToList()
        };
    }

    public async Task<RateCardExportFile> ExportAllAsync(string? exportedBy = null)
    {
        var rateCards = await _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RoomType)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RateCategory)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.MealPlan)
            .ToListAsync();

        return new RateCardExportFile
        {
            ExportedAt = DateTime.UtcNow,
            ExportedBy = exportedBy,
            RateCards = rateCards.Select(MapToExportDto).ToList()
        };
    }

    private async Task<RateCard?> GetRateCardForExportAsync(int id)
    {
        return await _db.RateCards
            .Include(r => r.InventoryItem)
                .ThenInclude(i => i!.Destination)
            .Include(r => r.DefaultMealPlan)
            .Include(r => r.Seasons.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RoomType)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.RateCategory)
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
                    .ThenInclude(r => r.MealPlan)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    private RateCardExportDto MapToExportDto(RateCard rc)
    {
        return new RateCardExportDto
        {
            Name = rc.Name,
            ContractCurrency = rc.ContractCurrency,
            ValidFrom = rc.ValidFrom,
            ValidTo = rc.ValidTo,
            Notes = rc.Notes,
            MealPlanCode = rc.DefaultMealPlan?.Code,
            InventoryItem = new InventoryItemExportDto
            {
                Name = rc.InventoryItem?.Name ?? "Unknown",
                Type = rc.InventoryItem?.Type ?? InventoryType.Hotel,
                Description = rc.InventoryItem?.Description,
                Address = rc.InventoryItem?.Address,
                Rating = rc.InventoryItem?.Rating,
                BaseCost = rc.InventoryItem?.BaseCost,
                ImageUrl = rc.InventoryItem?.ImageUrl,
                DestinationName = rc.InventoryItem?.Destination?.Name,
                DestinationCountryCode = rc.InventoryItem?.Destination?.CountryCode
            },
            Seasons = rc.Seasons.Select(s => new SeasonExportDto
            {
                Name = s.Name,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                SortOrder = s.SortOrder,
                IsBlackout = s.IsBlackout,
                Notes = s.Notes,
                Rates = s.Rates.Select(r => new RateExportDto
                {
                    RoomTypeCode = r.RoomType?.Code,
                    CategoryCode = r.RateCategory?.Code,
                    WeekdayRate = r.WeekdayRate,
                    WeekendRate = r.WeekendRate,
                    IsIncluded = r.IsIncluded,
                    MealPlanCode = r.MealPlan?.Code
                }).ToList()
            }).ToList()
        };
    }

    #endregion

    #region Import Operations

    public async Task<ImportPreviewDto> ValidateImportAsync(RateCardExportFile file)
    {
        var preview = new ImportPreviewDto { IsValid = true };

        if (file.RateCards == null || !file.RateCards.Any())
        {
            preview.IsValid = false;
            preview.ErrorMessage = "No rate cards found in import file";
            return preview;
        }

        // Check version compatibility
        if (file.ExportVersion != "1.0")
        {
            preview.Warnings.Add($"File version {file.ExportVersion} may have compatibility issues");
        }

        var idx = 0;
        foreach (var rcDto in file.RateCards)
        {
            idx++;
            
            // Validate required fields
            if (string.IsNullOrWhiteSpace(rcDto.InventoryItem?.Name))
            {
                preview.IsValid = false;
                preview.ErrorMessage = $"Rate card {idx}: Missing inventory item name";
                return preview;
            }

            // Check for existing inventory item
            var existingItem = await _db.InventoryItems
                .FirstOrDefaultAsync(i => i.Name == rcDto.InventoryItem.Name && i.Type == rcDto.InventoryItem.Type);

            // Check for duplicate rate card
            RateCard? existingRateCard = null;
            if (existingItem != null)
            {
                existingRateCard = await _db.RateCards
                    .FirstOrDefaultAsync(r => r.InventoryItemId == existingItem.Id && r.Name == rcDto.Name);
            }

            preview.Items.Add(new ImportPreviewItemDto
            {
                RateCardName = rcDto.Name,
                InventoryItemName = rcDto.InventoryItem.Name,
                InventoryType = rcDto.InventoryItem.Type,
                SeasonCount = rcDto.Seasons?.Count ?? 0,
                IsDuplicate = existingRateCard != null,
                ExistingRateCardId = existingRateCard?.Id,
                DuplicateAction = existingRateCard != null ? "skip" : null
            });
        }

        return preview;
    }

    public async Task<ImportResultDto> ExecuteImportAsync(RateCardExportFile file, Dictionary<int, string>? duplicateActions = null)
    {
        var result = new ImportResultDto { Success = true };
        duplicateActions ??= new Dictionary<int, string>();

        using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var idx = 0;
            foreach (var rcDto in file.RateCards)
            {
                idx++;
                
                // Get or create inventory item
                var inventoryItem = await GetOrCreateInventoryItemAsync(rcDto.InventoryItem);

                // Check for existing rate card
                var existingRateCard = await _db.RateCards
                    .FirstOrDefaultAsync(r => r.InventoryItemId == inventoryItem.Id && r.Name == rcDto.Name);

                if (existingRateCard != null)
                {
                    var action = duplicateActions.TryGetValue(idx - 1, out var a) ? a : "skip";
                    
                    switch (action)
                    {
                        case "skip":
                            result.SkippedCount++;
                            result.Messages.Add($"Skipped: {rcDto.Name} (already exists)");
                            continue;
                        
                        case "rename":
                            // Create with modified name
                            rcDto.Name = $"{rcDto.Name} (Imported {DateTime.UtcNow:yyyy-MM-dd})";
                            break;
                        
                        case "replace":
                            // Delete existing and recreate
                            await DeleteRateCardAsync(existingRateCard.Id);
                            break;
                    }
                }

                // Create rate card
                var rateCard = await CreateRateCardFromImportAsync(rcDto, inventoryItem);
                result.ImportedCount++;
                result.Messages.Add($"Imported: {rateCard.Name}");
            }

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            result.Success = false;
            result.ErrorMessage = $"Import failed: {ex.Message}";
        }

        return result;
    }

    private async Task<InventoryItem> GetOrCreateInventoryItemAsync(InventoryItemExportDto dto)
    {
        // Try to find existing item
        var existing = await _db.InventoryItems
            .FirstOrDefaultAsync(i => i.Name == dto.Name && i.Type == dto.Type);

        if (existing != null)
            return existing;

        // Get or create destination
        Destination? destination = null;
        if (!string.IsNullOrEmpty(dto.DestinationName))
        {
            destination = await _db.Destinations
                .FirstOrDefaultAsync(d => d.Name == dto.DestinationName);

            if (destination == null)
            {
                destination = new Destination
                {
                    Name = dto.DestinationName,
                    CountryCode = dto.DestinationCountryCode ?? "XX",
                    CountryName = dto.DestinationCountryCode ?? "Unknown",
                    IsActive = true
                };
                _db.Destinations.Add(destination);
                await _db.SaveChangesAsync();
            }
        }

        // Create new inventory item
        var item = new InventoryItem
        {
            Name = dto.Name,
            Type = dto.Type,
            Description = dto.Description,
            Address = dto.Address,
            Rating = dto.Rating,
            BaseCost = dto.BaseCost ?? 0m,
            ImageUrl = dto.ImageUrl,
            DestinationId = destination?.Id
        };
        _db.InventoryItems.Add(item);
        await _db.SaveChangesAsync();

        return item;
    }

    private async Task<RateCard> CreateRateCardFromImportAsync(RateCardExportDto dto, InventoryItem inventoryItem)
    {
        // Get meal plan if specified
        MealPlan? mealPlan = null;
        if (!string.IsNullOrEmpty(dto.MealPlanCode))
        {
            mealPlan = await _db.MealPlans.FirstOrDefaultAsync(m => m.Code == dto.MealPlanCode);
        }

        var rateCard = new RateCard
        {
            Name = dto.Name,
            InventoryItemId = inventoryItem.Id,
            ContractCurrency = dto.ContractCurrency,
            ValidFrom = dto.ValidFrom,
            ValidTo = dto.ValidTo,
            Notes = dto.Notes,
            DefaultMealPlanId = mealPlan?.Id,
            Status = RateCardStatus.Draft,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.RateCards.Add(rateCard);
        await _db.SaveChangesAsync();

        // Create seasons and rates
        foreach (var seasonDto in dto.Seasons)
        {
            var season = new RateSeason
            {
                RateCardId = rateCard.Id,
                Name = seasonDto.Name,
                StartDate = seasonDto.StartDate,
                EndDate = seasonDto.EndDate,
                SortOrder = seasonDto.SortOrder,
                IsBlackout = seasonDto.IsBlackout,
                Notes = seasonDto.Notes
            };
            _db.RateSeasons.Add(season);
            await _db.SaveChangesAsync();

            // Create rates
            foreach (var rateDto in seasonDto.Rates)
            {
                RoomType? roomType = null;
                RateCategory? category = null;
                MealPlan? rateMealPlan = null;

                // Get room type by code
                if (!string.IsNullOrEmpty(rateDto.RoomTypeCode))
                {
                    roomType = await _db.RoomTypes.FirstOrDefaultAsync(r => r.Code == rateDto.RoomTypeCode);
                    if (roomType == null)
                    {
                        // Create room type if not exists
                        roomType = new RoomType
                        {
                            Code = rateDto.RoomTypeCode,
                            Name = rateDto.RoomTypeCode,
                            IsActive = true
                        };
                        _db.RoomTypes.Add(roomType);
                        await _db.SaveChangesAsync();
                    }
                }

                // Get category by code
                if (!string.IsNullOrEmpty(rateDto.CategoryCode))
                {
                    category = await _db.RateCategories.FirstOrDefaultAsync(c => c.Code == rateDto.CategoryCode);
                }

                // Get meal plan override
                if (!string.IsNullOrEmpty(rateDto.MealPlanCode))
                {
                    rateMealPlan = await _db.MealPlans.FirstOrDefaultAsync(m => m.Code == rateDto.MealPlanCode);
                }

                // Create the rate
                var rate = new RoomRate
                {
                    RateSeasonId = season.Id,
                    RoomTypeId = roomType?.Id ?? 1, // Fallback to first room type
                    RateCategoryId = category?.Id,
                    MealPlanId = rateMealPlan?.Id,
                    WeekdayRate = rateDto.WeekdayRate,
                    WeekendRate = rateDto.WeekendRate,
                    IsIncluded = rateDto.IsIncluded
                };
                _db.RoomRates.Add(rate);
            }
            await _db.SaveChangesAsync();
        }

        return rateCard;
    }

    private async Task DeleteRateCardAsync(int id)
    {
        var rateCard = await _db.RateCards
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rateCard != null)
        {
            foreach (var season in rateCard.Seasons)
            {
                _db.RoomRates.RemoveRange(season.Rates);
            }
            _db.RateSeasons.RemoveRange(rateCard.Seasons);
            _db.RateCards.Remove(rateCard);
            await _db.SaveChangesAsync();
        }
    }

    #endregion

    #region Duplicate with Date Shift

    public async Task<RateCard> DuplicateWithDateShiftAsync(int id, int monthsToShift)
    {
        var source = await _db.RateCards
            .Include(r => r.Seasons)
                .ThenInclude(s => s.Rates)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new InvalidOperationException($"Rate card {id} not found");

        var newCard = new RateCard
        {
            Name = $"{source.Name} ({DateTime.UtcNow.AddMonths(monthsToShift).Year})",
            InventoryItemId = source.InventoryItemId,
            DefaultMealPlanId = source.DefaultMealPlanId,
            ContractCurrency = source.ContractCurrency,
            ValidFrom = source.ValidFrom?.AddMonths(monthsToShift),
            ValidTo = source.ValidTo?.AddMonths(monthsToShift),
            Notes = source.Notes,
            Status = RateCardStatus.Draft,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.RateCards.Add(newCard);
        await _db.SaveChangesAsync();

        // Copy seasons with shifted dates
        foreach (var sourceSeason in source.Seasons)
        {
            var newSeason = new RateSeason
            {
                RateCardId = newCard.Id,
                Name = sourceSeason.Name,
                StartDate = sourceSeason.StartDate.AddMonths(monthsToShift),
                EndDate = sourceSeason.EndDate.AddMonths(monthsToShift),
                SortOrder = sourceSeason.SortOrder,
                IsBlackout = sourceSeason.IsBlackout,
                Notes = sourceSeason.Notes
            };
            _db.RateSeasons.Add(newSeason);
            await _db.SaveChangesAsync();

            // Copy rates
            foreach (var sourceRate in sourceSeason.Rates)
            {
                _db.RoomRates.Add(new RoomRate
                {
                    RateSeasonId = newSeason.Id,
                    RoomTypeId = sourceRate.RoomTypeId,
                    RateCategoryId = sourceRate.RateCategoryId,
                    MealPlanId = sourceRate.MealPlanId,
                    WeekdayRate = sourceRate.WeekdayRate,
                    WeekendRate = sourceRate.WeekendRate,
                    IsIncluded = sourceRate.IsIncluded
                });
            }
        }
        await _db.SaveChangesAsync();

        return newCard;
    }

    #endregion
}
