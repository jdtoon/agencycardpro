using AgencyCardPro.Modules.Auth.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace AgencyCardPro.Modules.Auth.Services;

/// <summary>
/// Service for checking user permissions.
/// Centralizes all permission logic including admin bypass.
/// </summary>
public interface IPermissionService
{
    // Current user helpers
    string? GetCurrentUserId();
    Task<ApplicationUser?> GetCurrentUserAsync();
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    
    // Global permissions
    bool CanManageInventory();
    bool CanAccessSettings();
    bool CanManageUsers();
    bool CanManageMasterData();
    
    // Rate Card permissions
    bool CanCreateRateCard();
    bool CanEditRateCard(RateCard rateCard);
    bool CanEditRateCard(string? createdByUserId);
    bool CanDeleteRateCard(RateCard rateCard);
    bool CanDeleteRateCard(string? createdByUserId);
    
    // Quote permissions
    bool CanCreateQuote();
    bool CanEditQuote(Quote quote);
    bool CanEditQuote(string? createdByUserId);
    bool CanDeleteQuote(Quote quote);
    bool CanDeleteQuote(string? createdByUserId);
}

public class PermissionService : IPermissionService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<ApplicationUser> _userManager;
    private ApplicationUser? _cachedUser;
    private bool _userLoaded;

    public PermissionService(
        IHttpContextAccessor httpContextAccessor,
        UserManager<ApplicationUser> userManager)
    {
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public string? GetCurrentUserId()
    {
        return User?.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    public async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        if (_userLoaded) return _cachedUser;
        
        var userId = GetCurrentUserId();
        if (userId == null) return null;
        
        _cachedUser = await _userManager.FindByIdAsync(userId);
        _userLoaded = true;
        return _cachedUser;
    }

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public bool IsAdmin => User?.HasClaim("IsAdmin", "true") ?? false;

    // === Global Permissions ===

    public bool CanManageInventory()
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;
        return User?.HasClaim("CanManageInventory", "true") ?? false;
    }

    public bool CanAccessSettings()
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;
        return User?.HasClaim("CanAccessSettings", "true") ?? false;
    }

    public bool CanManageUsers()
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;
        return User?.HasClaim("CanManageUsers", "true") ?? false;
    }

    public bool CanManageMasterData()
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;
        return User?.HasClaim("CanManageMasterData", "true") ?? false;
    }

    // === Rate Card Permissions ===

    public bool CanCreateRateCard()
    {
        // All authenticated users can create rate cards
        return IsAuthenticated;
    }

    public bool CanEditRateCard(RateCard rateCard) => CanEditRateCard(rateCard.CreatedByUserId);

    public bool CanEditRateCard(string? createdByUserId)
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;
        
        // Can edit all
        if (User?.HasClaim("CanManageAllRateCards", "true") ?? false) return true;
        
        // Can edit own
        var currentUserId = GetCurrentUserId();
        return currentUserId != null && currentUserId == createdByUserId;
    }

    public bool CanDeleteRateCard(RateCard rateCard) => CanDeleteRateCard(rateCard.CreatedByUserId);

    public bool CanDeleteRateCard(string? createdByUserId)
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;
        
        // Must have delete permission
        if (!(User?.HasClaim("CanDeleteRateCards", "true") ?? false)) return false;
        
        // If can manage all, can delete any
        if (User?.HasClaim("CanManageAllRateCards", "true") ?? false) return true;
        
        // Otherwise, can only delete own
        var currentUserId = GetCurrentUserId();
        return currentUserId != null && currentUserId == createdByUserId;
    }

    // === Quote Permissions ===

    public bool CanCreateQuote()
    {
        // All authenticated users can create quotes
        return IsAuthenticated;
    }

    public bool CanEditQuote(Quote quote) => CanEditQuote(quote.CreatedByUserId);

    public bool CanEditQuote(string? createdByUserId)
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;
        
        // Can edit all
        if (User?.HasClaim("CanManageAllQuotes", "true") ?? false) return true;
        
        // Can edit own
        var currentUserId = GetCurrentUserId();
        return currentUserId != null && currentUserId == createdByUserId;
    }

    public bool CanDeleteQuote(Quote quote) => CanDeleteQuote(quote.CreatedByUserId);

    public bool CanDeleteQuote(string? createdByUserId)
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;
        
        // Must have delete permission
        if (!(User?.HasClaim("CanDeleteQuotes", "true") ?? false)) return false;
        
        // If can manage all, can delete any
        if (User?.HasClaim("CanManageAllQuotes", "true") ?? false) return true;
        
        // Otherwise, can only delete own
        var currentUserId = GetCurrentUserId();
        return currentUserId != null && currentUserId == createdByUserId;
    }
}
