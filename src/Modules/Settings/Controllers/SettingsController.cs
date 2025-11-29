using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using AgencyCardPro.Modules.Settings.Events;
using AgencyCardPro.Modules.Settings.Views;
using AgencyCardPro.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Settings.Controllers;

public class SettingsController : SwapController
{
    private readonly AppDbContext _context;
    private readonly ICurrencyService _currencyService;
    private readonly ICountryService _countryService;

    public SettingsController(AppDbContext context, ICurrencyService currencyService, ICountryService countryService)
    {
        _context = context;
        _currencyService = currencyService;
        _countryService = countryService;
    }

    // ===== MAIN SETTINGS PAGE =====
    
    [HttpGet]
    public IActionResult Index(string tab = "room-types", string? categoryType = null)
    {
        ViewData["ActiveTab"] = tab;
        
        // Handle rate category type for the rate-categories tab
        if (tab == "rate-categories")
        {
            var type = categoryType?.ToLower() switch
            {
                "flight" => InventoryType.Flight,
                "excursion" => InventoryType.Excursion,
                "transfer" => InventoryType.Transfer,
                "visa" => InventoryType.Visa,
                _ => InventoryType.Flight
            };
            ViewData["RateCategoryType"] = type;
        }
        
        return SwapView();
    }

    // ===== ROOM TYPES =====
    
    [HttpGet]
    public async Task<IActionResult> RoomTypes()
    {
        var items = await _context.RoomTypes
            .OrderBy(x => x.SortOrder)
            .ToListAsync();
        return PartialView(SettingsViews.Partials.RoomTypesList, items);
    }

    [HttpGet]
    public IActionResult CreateRoomType()
    {
        return PartialView(SettingsViews.Partials.RoomTypeModal, new RoomType { Code = "", Name = "" });
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoomType(RoomType model)
    {
        if (string.IsNullOrWhiteSpace(model.Code))
        {
            return SwapResponse()
                .WithErrorToast("Code is required")
                .Build();
        }

        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse()
                .WithErrorToast("Name is required")
                .Build();
        }

        var maxOrder = await _context.RoomTypes.MaxAsync(x => (int?)x.SortOrder) ?? 0;
        model.SortOrder = maxOrder + 1;
        
        _context.RoomTypes.Add(model);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Roomtype.Created).Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditRoomType(int id)
    {
        var item = await _context.RoomTypes.FindAsync(id);
        if (item == null) return NotFound();
        return PartialView(SettingsViews.Partials.RoomTypeModal, item);
    }

    [HttpPost]
    public async Task<IActionResult> EditRoomType(RoomType model)
    {
        var item = await _context.RoomTypes.FindAsync(model.Id);
        if (item == null) return NotFound();

        item.Name = model.Name;
        item.Description = model.Description;
        item.IsActive = model.IsActive;
        
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Roomtype.Updated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteRoomType(int id)
    {
        var item = await _context.RoomTypes.FindAsync(id);
        if (item == null) return NotFound();

        // Check if in use
        var inUse = await _context.RoomRates.AnyAsync(r => r.RoomTypeId == id);
        if (inUse)
        {
            return SwapResponse()
                .WithErrorToast("Cannot delete - room type is in use by rate cards")
                .Build();
        }

        _context.RoomTypes.Remove(item);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Roomtype.Deleted).Build();
    }

    [HttpPost]
    public async Task<IActionResult> ReorderRoomTypes([FromBody] List<int> ids)
    {
        var items = await _context.RoomTypes
            .Where(x => ids.Contains(x.Id))
            .ToListAsync();

        for (int i = 0; i < ids.Count; i++)
        {
            var item = items.FirstOrDefault(x => x.Id == ids[i]);
            if (item != null) item.SortOrder = i + 1;
        }

        await _context.SaveChangesAsync();
        return Ok();
    }

    // ===== MEAL PLANS =====
    
    [HttpGet]
    public async Task<IActionResult> MealPlans()
    {
        var items = await _context.MealPlans
            .OrderBy(x => x.SortOrder)
            .ToListAsync();
        return PartialView(SettingsViews.Partials.MealPlansList, items);
    }

    [HttpGet]
    public IActionResult CreateMealPlan()
    {
        return PartialView(SettingsViews.Partials.MealPlanModal, new MealPlan { Code = "", Name = "" });
    }

    [HttpPost]
    public async Task<IActionResult> CreateMealPlan(MealPlan model)
    {
        if (string.IsNullOrWhiteSpace(model.Code) || string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse()
                .WithErrorToast("Code and Name are required")
                .Build();
        }

        // Check for duplicate code
        if (await _context.MealPlans.AnyAsync(x => x.Code == model.Code))
        {
            return SwapResponse()
                .WithErrorToast("A meal plan with this code already exists")
                .Build();
        }

        var maxOrder = await _context.MealPlans.MaxAsync(x => (int?)x.SortOrder) ?? 0;
        model.SortOrder = maxOrder + 1;
        
        _context.MealPlans.Add(model);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Mealplan.Created).Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditMealPlan(int id)
    {
        var item = await _context.MealPlans.FindAsync(id);
        if (item == null) return NotFound();
        return PartialView(SettingsViews.Partials.MealPlanModal, item);
    }

    [HttpPost]
    public async Task<IActionResult> EditMealPlan(MealPlan model)
    {
        var item = await _context.MealPlans.FindAsync(model.Id);
        if (item == null) return NotFound();

        item.Code = model.Code;
        item.Name = model.Name;
        item.Description = model.Description;
        item.IsActive = model.IsActive;
        
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Mealplan.Updated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteMealPlan(int id)
    {
        var item = await _context.MealPlans.FindAsync(id);
        if (item == null) return NotFound();

        // Check if in use
        var inUse = await _context.RateCards.AnyAsync(r => r.DefaultMealPlanId == id) ||
                    await _context.RoomRates.AnyAsync(r => r.MealPlanId == id);
        if (inUse)
        {
            return SwapResponse()
                .WithErrorToast("Cannot delete - meal plan is in use")
                .Build();
        }

        _context.MealPlans.Remove(item);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Mealplan.Deleted).Build();
    }

    // ===== CURRENCIES =====
    
    [HttpGet]
    public async Task<IActionResult> Currencies()
    {
        var items = await _context.Currencies
            .OrderByDescending(x => x.IsBaseCurrency)
            .ThenBy(x => x.Code)
            .ToListAsync();
        return PartialView(SettingsViews.Partials.CurrenciesList, items);
    }

    [HttpGet]
    public IActionResult CreateCurrency()
    {
        return PartialView(SettingsViews.Partials.CurrencyModal, new Currency { Code = "", Name = "" });
    }

    [HttpPost]
    public async Task<IActionResult> CreateCurrency(Currency model)
    {
        if (string.IsNullOrWhiteSpace(model.Code) || string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse()
                .WithErrorToast("Code and Name are required")
                .Build();
        }

        model.Code = model.Code.ToUpper();

        // Check for duplicate code
        if (await _context.Currencies.AnyAsync(x => x.Code == model.Code))
        {
            return SwapResponse()
                .WithErrorToast("A currency with this code already exists")
                .Build();
        }

        // If this is base currency, unset others
        if (model.IsBaseCurrency)
        {
            var others = await _context.Currencies.Where(x => x.IsBaseCurrency).ToListAsync();
            foreach (var c in others) c.IsBaseCurrency = false;
        }
        
        model.LastManualUpdate = DateTime.UtcNow;
        _context.Currencies.Add(model);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Currency.Created).Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditCurrency(int id)
    {
        var item = await _context.Currencies.FindAsync(id);
        if (item == null) return NotFound();
        return PartialView(SettingsViews.Partials.CurrencyModal, item);
    }

    [HttpPost]
    public async Task<IActionResult> EditCurrency(Currency model)
    {
        var item = await _context.Currencies.FindAsync(model.Id);
        if (item == null) return NotFound();

        // If setting as base currency, unset others
        if (model.IsBaseCurrency && !item.IsBaseCurrency)
        {
            var others = await _context.Currencies.Where(x => x.IsBaseCurrency).ToListAsync();
            foreach (var c in others) c.IsBaseCurrency = false;
        }

        item.Code = model.Code.ToUpper();
        item.Name = model.Name;
        item.Symbol = model.Symbol;
        item.ExchangeRate = model.ExchangeRate;
        item.DefaultMarkup = model.DefaultMarkup;
        item.RoundingRule = model.RoundingRule;
        item.IsBaseCurrency = model.IsBaseCurrency;
        item.IsActive = model.IsActive;
        item.LastManualUpdate = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Currency.Updated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCurrency(int id)
    {
        var item = await _context.Currencies.FindAsync(id);
        if (item == null) return NotFound();

        if (item.IsBaseCurrency)
        {
            return SwapResponse()
                .WithErrorToast("Cannot delete the base currency")
                .Build();
        }

        _context.Currencies.Remove(item);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Currency.Deleted).Build();
    }

    [HttpPost]
    public async Task<IActionResult> FetchCurrencyRates()
    {
        var count = await _currencyService.UpdateRatesFromApiAsync();
        
        if (count == 0)
        {
            return SwapResponse()
                .WithErrorToast("Failed to fetch rates from API")
                .Build();
        }

        return SwapResponse()
            .WithTrigger(SettingsEvents.Currency.Updated)
            .WithSuccessToast($"Updated {count} currency rates")
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> SetBaseCurrency(int id)
    {
        var item = await _context.Currencies.FindAsync(id);
        if (item == null) return NotFound();

        // Unset all others
        var all = await _context.Currencies.ToListAsync();
        foreach (var c in all) c.IsBaseCurrency = c.Id == id;

        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Currency.Updated).Build();
    }

    // ===== DESTINATIONS =====
    
    [HttpGet]
    public async Task<IActionResult> Destinations()
    {
        var items = await _context.Destinations
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .ToListAsync();
        return PartialView(SettingsViews.Partials.DestinationsList, items);
    }

    [HttpGet]
    public IActionResult CreateDestination()
    {
        return PartialView(SettingsViews.Partials.DestinationModal, new Destination { Name = "" });
    }

    [HttpPost]
    public async Task<IActionResult> CreateDestination(Destination model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse()
                .WithErrorToast("Name is required")
                .Build();
        }

        var maxOrder = await _context.Destinations.MaxAsync(x => (int?)x.SortOrder) ?? 0;
        model.SortOrder = maxOrder + 1;
        
        _context.Destinations.Add(model);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Destination.Created).Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditDestination(int id)
    {
        var item = await _context.Destinations.FindAsync(id);
        if (item == null) return NotFound();
        return PartialView(SettingsViews.Partials.DestinationModal, item);
    }

    [HttpPost]
    public async Task<IActionResult> EditDestination(Destination model)
    {
        var item = await _context.Destinations.FindAsync(model.Id);
        if (item == null) return NotFound();

        item.Name = model.Name;
        item.CountryCode = model.CountryCode;
        item.CountryName = model.CountryName;
        item.Region = model.Region;
        item.IsActive = model.IsActive;
        
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Destination.Updated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteDestination(int id)
    {
        var item = await _context.Destinations.FindAsync(id);
        if (item == null) return NotFound();

        // Check if in use
        var inUse = await _context.InventoryItems.AnyAsync(x => x.DestinationId == id);
        if (inUse)
        {
            return SwapResponse()
                .WithErrorToast("Cannot delete - destination is in use by inventory items")
                .Build();
        }

        _context.Destinations.Remove(item);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Destination.Deleted).Build();
    }

    [HttpGet]
    public async Task<IActionResult> SearchCountries(string q = "")
    {
        var countries = await _countryService.SearchCountriesAsync(q);
        return Json(countries);
    }

    // ===== SUPPLIERS =====
    
    [HttpGet]
    public async Task<IActionResult> Suppliers()
    {
        var items = await _context.Suppliers
            .OrderBy(x => x.Name)
            .ToListAsync();
        return PartialView(SettingsViews.Partials.SuppliersList, items);
    }

    [HttpGet]
    public IActionResult CreateSupplier()
    {
        return PartialView(SettingsViews.Partials.SupplierModal, new Supplier { Name = "" });
    }

    [HttpPost]
    public async Task<IActionResult> CreateSupplier(Supplier model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse()
                .WithErrorToast("Name is required")
                .Build();
        }

        _context.Suppliers.Add(model);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Supplier.Created).Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditSupplier(int id)
    {
        var item = await _context.Suppliers.FindAsync(id);
        if (item == null) return NotFound();
        return PartialView(SettingsViews.Partials.SupplierModal, item);
    }

    [HttpPost]
    public async Task<IActionResult> EditSupplier(Supplier model)
    {
        var item = await _context.Suppliers.FindAsync(model.Id);
        if (item == null) return NotFound();

        item.Name = model.Name;
        item.ContactName = model.ContactName;
        item.ContactEmail = model.ContactEmail;
        item.ContactPhone = model.ContactPhone;
        item.Notes = model.Notes;
        item.IsActive = model.IsActive;
        
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Supplier.Updated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteSupplier(int id)
    {
        var item = await _context.Suppliers.FindAsync(id);
        if (item == null) return NotFound();

        // Check if in use
        var inUse = await _context.InventoryItems.AnyAsync(x => x.SupplierId == id);
        if (inUse)
        {
            return SwapResponse()
                .WithErrorToast("Cannot delete - supplier is in use by inventory items")
                .Build();
        }

        _context.Suppliers.Remove(item);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Supplier.Deleted).Build();
    }

    // ===== RATE CATEGORIES =====
    
    [HttpGet]
    public async Task<IActionResult> RateCategories(InventoryType? type = null)
    {
        // Default to Flight if no type specified
        var filterType = type ?? InventoryType.Flight;
        
        var items = await _context.RateCategories
            .Where(x => x.ForType == filterType)
            .OrderBy(x => x.SortOrder)
            .ToListAsync();
            
        ViewData["CurrentType"] = filterType;
        return PartialView(SettingsViews.Partials.RateCategoriesList, items);
    }

    [HttpGet]
    public IActionResult CreateRateCategory(InventoryType type)
    {
        return PartialView(SettingsViews.Partials.RateCategoryModal, new RateCategory 
        { 
            Code = "", 
            Name = "", 
            ForType = type 
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateRateCategory(RateCategory model)
    {
        if (string.IsNullOrWhiteSpace(model.Code))
        {
            return SwapResponse()
                .WithErrorToast("Code is required")
                .Build();
        }

        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return SwapResponse()
                .WithErrorToast("Name is required")
                .Build();
        }

        // Check for duplicate code within the same type
        if (await _context.RateCategories.AnyAsync(x => x.ForType == model.ForType && x.Code == model.Code.ToUpper()))
        {
            return SwapResponse()
                .WithErrorToast("A category with this code already exists for this type")
                .Build();
        }

        model.Code = model.Code.ToUpper();
        var maxOrder = await _context.RateCategories
            .Where(x => x.ForType == model.ForType)
            .MaxAsync(x => (int?)x.SortOrder) ?? 0;
        model.SortOrder = maxOrder + 1;
        
        _context.RateCategories.Add(model);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Ratecategory.Created).Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditRateCategory(int id)
    {
        var item = await _context.RateCategories.FindAsync(id);
        if (item == null) return NotFound();
        return PartialView(SettingsViews.Partials.RateCategoryModal, item);
    }

    [HttpPost]
    public async Task<IActionResult> EditRateCategory(RateCategory model)
    {
        var item = await _context.RateCategories.FindAsync(model.Id);
        if (item == null) return NotFound();

        // Check for duplicate code within the same type (excluding self)
        if (await _context.RateCategories.AnyAsync(x => x.ForType == item.ForType && x.Code == model.Code.ToUpper() && x.Id != model.Id))
        {
            return SwapResponse()
                .WithErrorToast("A category with this code already exists for this type")
                .Build();
        }

        item.Code = model.Code.ToUpper();
        item.Name = model.Name;
        item.Description = model.Description;
        item.Capacity = model.Capacity;
        item.IsActive = model.IsActive;
        
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Ratecategory.Updated).Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteRateCategory(int id)
    {
        var item = await _context.RateCategories.FindAsync(id);
        if (item == null) return NotFound();

        // Check if in use
        var inUse = await _context.RoomRates.AnyAsync(r => r.RateCategoryId == id);
        if (inUse)
        {
            return SwapResponse()
                .WithErrorToast("Cannot delete - category is in use by rate cards")
                .Build();
        }

        _context.RateCategories.Remove(item);
        await _context.SaveChangesAsync();

        return SwapEvent(SettingsEvents.Ratecategory.Deleted).Build();
    }

    [HttpPost]
    public async Task<IActionResult> ReorderRateCategories([FromBody] List<int> ids)
    {
        var items = await _context.RateCategories
            .Where(x => ids.Contains(x.Id))
            .ToListAsync();

        for (int i = 0; i < ids.Count; i++)
        {
            var item = items.FirstOrDefault(x => x.Id == ids[i]);
            if (item != null) item.SortOrder = i + 1;
        }

        await _context.SaveChangesAsync();
        return Ok();
    }
    
    // ===== AGENCY SETTINGS =====
    
    [HttpGet]
    public async Task<IActionResult> AgencySettings()
    {
        // Get or create the singleton agency settings
        var settings = await _context.AgencySettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new AgencySettings();
            _context.AgencySettings.Add(settings);
            await _context.SaveChangesAsync();
        }
        
        return PartialView(SettingsViews.Partials.AgencySettings, settings);
    }
    
    [HttpPost]
    public async Task<IActionResult> SaveAgencySettings(AgencySettings model)
    {
        if (string.IsNullOrWhiteSpace(model.AgencyName))
        {
            return SwapResponse()
                .WithErrorToast("Agency name is required")
                .Build();
        }
        
        var settings = await _context.AgencySettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new AgencySettings();
            _context.AgencySettings.Add(settings);
        }
        
        // Update properties
        settings.AgencyName = model.AgencyName;
        settings.LogoUrl = model.LogoUrl;
        settings.Address = model.Address;
        settings.Phone = model.Phone;
        settings.Email = model.Email;
        settings.Website = model.Website;
        settings.PrimaryColor = model.PrimaryColor ?? "#10B981";
        settings.SecondaryColor = model.SecondaryColor ?? "#064E3B";
        settings.PdfFooterText = model.PdfFooterText;
        settings.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        
        return SwapResponse()
            .WithTrigger(SettingsEvents.Agency.Updated)
            .WithSuccessToast("Agency settings saved")
            .Build();
    }
}
