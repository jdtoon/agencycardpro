using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Settings.Services;

/// <summary>
/// Service for master data operations (Room Types, Meal Plans, Currencies, etc.)
/// Provides shared queries and validation logic for the Settings module.
/// </summary>
public interface ISettingsService
{
    // Room Types
    Task<List<RoomType>> GetRoomTypesAsync();
    Task<bool> IsRoomTypeInUseAsync(int id);
    
    // Meal Plans
    Task<List<MealPlan>> GetMealPlansAsync();
    Task<bool> IsMealPlanInUseAsync(int id);
    Task<bool> MealPlanCodeExistsAsync(string code, int? excludeId = null);
    
    // Currencies
    Task<List<Currency>> GetCurrenciesAsync();
    Task<Currency?> GetBaseCurrencyAsync();
    Task<bool> CurrencyCodeExistsAsync(string code, int? excludeId = null);
    Task ClearBaseCurrencyFlagAsync();
    
    // Destinations
    Task<List<Destination>> GetDestinationsAsync();
    Task<bool> IsDestinationInUseAsync(int id);
    
    // Suppliers
    Task<List<Supplier>> GetSuppliersAsync();
    Task<bool> IsSupplierInUseAsync(int id);
    
    // Rate Categories
    Task<List<RateCategory>> GetRateCategoriesAsync(InventoryType? type = null);
    Task<bool> IsRateCategoryInUseAsync(int id);
}

public class SettingsService : ISettingsService
{
    private readonly AppDbContext _db;

    public SettingsService(AppDbContext db)
    {
        _db = db;
    }

    #region Room Types

    public async Task<List<RoomType>> GetRoomTypesAsync()
    {
        return await _db.RoomTypes
            .OrderBy(x => x.SortOrder)
            .ToListAsync();
    }

    public async Task<bool> IsRoomTypeInUseAsync(int id)
    {
        return await _db.RoomRates.AnyAsync(r => r.RoomTypeId == id);
    }

    #endregion

    #region Meal Plans

    public async Task<List<MealPlan>> GetMealPlansAsync()
    {
        return await _db.MealPlans
            .OrderBy(x => x.SortOrder)
            .ToListAsync();
    }

    public async Task<bool> IsMealPlanInUseAsync(int id)
    {
        return await _db.RateCards.AnyAsync(r => r.DefaultMealPlanId == id) ||
               await _db.RoomRates.AnyAsync(r => r.MealPlanId == id);
    }

    public async Task<bool> MealPlanCodeExistsAsync(string code, int? excludeId = null)
    {
        var query = _db.MealPlans.Where(x => x.Code == code);
        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }

    #endregion

    #region Currencies

    public async Task<List<Currency>> GetCurrenciesAsync()
    {
        return await _db.Currencies
            .OrderByDescending(x => x.IsBaseCurrency)
            .ThenBy(x => x.Code)
            .ToListAsync();
    }

    public async Task<Currency?> GetBaseCurrencyAsync()
    {
        return await _db.Currencies.FirstOrDefaultAsync(c => c.IsBaseCurrency);
    }

    public async Task<bool> CurrencyCodeExistsAsync(string code, int? excludeId = null)
    {
        var query = _db.Currencies.Where(x => x.Code == code);
        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }

    public async Task ClearBaseCurrencyFlagAsync()
    {
        var others = await _db.Currencies.Where(x => x.IsBaseCurrency).ToListAsync();
        foreach (var c in others)
        {
            c.IsBaseCurrency = false;
        }
        await _db.SaveChangesAsync();
    }

    #endregion

    #region Destinations

    public async Task<List<Destination>> GetDestinationsAsync()
    {
        return await _db.Destinations
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<bool> IsDestinationInUseAsync(int id)
    {
        return await _db.InventoryItems.AnyAsync(x => x.DestinationId == id);
    }

    #endregion

    #region Suppliers

    public async Task<List<Supplier>> GetSuppliersAsync()
    {
        return await _db.Suppliers
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<bool> IsSupplierInUseAsync(int id)
    {
        return await _db.InventoryItems.AnyAsync(x => x.SupplierId == id);
    }

    #endregion

    #region Rate Categories

    public async Task<List<RateCategory>> GetRateCategoriesAsync(InventoryType? type = null)
    {
        var query = _db.RateCategories.AsQueryable();
        
        if (type.HasValue)
        {
            query = query.Where(c => c.ForType == type.Value);
        }
        
        return await query
            .OrderBy(c => c.ForType)
            .ThenBy(c => c.SortOrder)
            .ToListAsync();
    }

    public async Task<bool> IsRateCategoryInUseAsync(int id)
    {
        return await _db.RoomRates.AnyAsync(r => r.RateCategoryId == id);
    }

    #endregion
}
