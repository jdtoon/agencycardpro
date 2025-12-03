using AgencyCardPro.Data;
using AgencyCardPro.Infrastructure;
using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Auth.Events;
using AgencyCardPro.Modules.Auth.Services;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using AgencyCardPro.Modules.Settings.Events;
using AgencyCardPro.Modules.Settings.Views;
using AgencyCardPro.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Settings.Controllers;

[Authorize]
[RequirePermission("CanAccessSettings")]
public class SettingsController : SwapController
{
    private readonly AppDbContext _context;
    private readonly ICurrencyService _currencyService;
    private readonly ICountryService _countryService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuthService _authService;

    public SettingsController(
        AppDbContext context, 
        ICurrencyService currencyService, 
        ICountryService countryService,
        UserManager<ApplicationUser> userManager,
        IAuthService authService)
    {
        _context = context;
        _currencyService = currencyService;
        _countryService = countryService;
        _userManager = userManager;
        _authService = authService;
    }

    // ===== MAIN SETTINGS PAGE =====
    
    [HttpGet]
    public IActionResult Index(string tab = "agency", string? categoryType = null)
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

    // ===== USERS =====
    
    [HttpGet]
    [RequirePermission("CanManageUsers")]
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users
            .OrderByDescending(u => u.IsAdmin)
            .ThenBy(u => u.FullName)
            .Select(u => new UserListItemDto
            {
                Id = u.Id,
                Email = u.Email ?? "",
                FullName = u.FullName,
                IsAdmin = u.IsAdmin,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync();
            
        return PartialView(SettingsViews.Partials.UsersList, users);
    }
    
    [HttpGet]
    [RequirePermission("CanManageUsers")]
    public IActionResult CreateUser()
    {
        return PartialView(SettingsViews.Partials.UserModal, new UserDto { IsActive = true });
    }
    
    [HttpPost]
    [RequirePermission("CanManageUsers")]
    public async Task<IActionResult> CreateUser(UserDto model)
    {
        if (string.IsNullOrWhiteSpace(model.Email))
        {
            return SwapResponse().WithErrorToast("Email is required").Build();
        }
        
        if (string.IsNullOrWhiteSpace(model.FullName))
        {
            return SwapResponse().WithErrorToast("Full name is required").Build();
        }
        
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            return SwapResponse().WithErrorToast("Password is required").Build();
        }
        
        var permissions = new UserPermissions
        {
            CanManageInventory = model.CanManageInventory,
            CanManageAllRateCards = model.CanManageAllRateCards,
            CanDeleteRateCards = model.CanDeleteRateCards,
            CanManageAllQuotes = model.CanManageAllQuotes,
            CanDeleteQuotes = model.CanDeleteQuotes,
            CanAccessSettings = model.CanAccessSettings,
            CanManageMasterData = model.CanManageMasterData,
            CanManageUsers = model.CanManageUsers,
            CanSendEmail = model.CanSendEmail,
            CanViewEmailHistory = model.CanViewEmailHistory,
            CanViewClients = model.CanViewClients,
            CanManageClients = model.CanManageClients,
            CanManageTemplates = model.CanManageTemplates
        };
        
        var result = await _authService.CreateUserAsync(model.Email, model.FullName, model.Password, model.IsAdmin, permissions);
        
        if (!result.Succeeded)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Failed to create user").Build();
        }
        
        return SwapEvent(AuthEvents.Auth.User.Created).Build();
    }
    
    [HttpGet]
    [RequirePermission("CanManageUsers")]
    public async Task<IActionResult> EditUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        
        var model = new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? "",
            FullName = user.FullName,
            IsAdmin = user.IsAdmin,
            IsActive = user.IsActive,
            CanManageInventory = user.CanManageInventory,
            CanManageAllRateCards = user.CanManageAllRateCards,
            CanDeleteRateCards = user.CanDeleteRateCards,
            CanManageAllQuotes = user.CanManageAllQuotes,
            CanDeleteQuotes = user.CanDeleteQuotes,
            CanAccessSettings = user.CanAccessSettings,
            CanManageMasterData = user.CanManageMasterData,
            CanManageUsers = user.CanManageUsers,
            CanSendEmail = user.CanSendEmail,
            CanViewEmailHistory = user.CanViewEmailHistory,
            CanViewClients = user.CanViewClients,
            CanManageClients = user.CanManageClients,
            CanManageTemplates = user.CanManageTemplates
        };
        
        return PartialView(SettingsViews.Partials.UserModal, model);
    }
    
    [HttpPost]
    [RequirePermission("CanManageUsers")]
    public async Task<IActionResult> EditUser(UserDto model)
    {
        if (string.IsNullOrWhiteSpace(model.Id))
        {
            return SwapResponse().WithErrorToast("User not found").Build();
        }
        
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null) return NotFound();
        
        user.FullName = model.FullName;
        user.IsAdmin = model.IsAdmin;
        user.IsActive = model.IsActive;
        
        // Update permissions (only if not admin)
        if (!model.IsAdmin)
        {
            user.CanManageInventory = model.CanManageInventory;
            user.CanManageAllRateCards = model.CanManageAllRateCards;
            user.CanDeleteRateCards = model.CanDeleteRateCards;
            user.CanManageAllQuotes = model.CanManageAllQuotes;
            user.CanDeleteQuotes = model.CanDeleteQuotes;
            user.CanAccessSettings = model.CanAccessSettings;
            user.CanManageMasterData = model.CanManageMasterData;
            user.CanManageUsers = model.CanManageUsers;
            user.CanSendEmail = model.CanSendEmail;
            user.CanViewEmailHistory = model.CanViewEmailHistory;
            user.CanViewClients = model.CanViewClients;
            user.CanManageClients = model.CanManageClients;
            user.CanManageTemplates = model.CanManageTemplates;
        }
        
        var result = await _userManager.UpdateAsync(user);
        
        if (!result.Succeeded)
        {
            var error = result.Errors.FirstOrDefault()?.Description ?? "Failed to update user";
            return SwapResponse().WithErrorToast(error).Build();
        }
        
        return SwapEvent(AuthEvents.Auth.User.Updated).Build();
    }
    
    [HttpGet]
    [RequirePermission("CanManageUsers")]
    public IActionResult ResetUserPassword(string id)
    {
        return PartialView(SettingsViews.Partials.ResetPasswordModal, new ResetPasswordDto { UserId = id });
    }
    
    [HttpPost]
    [RequirePermission("CanManageUsers")]
    public async Task<IActionResult> ResetUserPassword(ResetPasswordDto model)
    {
        if (string.IsNullOrWhiteSpace(model.NewPassword))
        {
            return SwapResponse().WithErrorToast("New password is required").Build();
        }
        
        if (model.NewPassword != model.ConfirmPassword)
        {
            return SwapResponse().WithErrorToast("Passwords do not match").Build();
        }
        
        var result = await _authService.ResetPasswordAsync(model.UserId, model.NewPassword);
        
        if (!result.Succeeded)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Failed to reset password").Build();
        }
        
        return SwapEvent(AuthEvents.Auth.User.Passwordreset).Build();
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
        return PartialView("_CountryResults", countries);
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
}
