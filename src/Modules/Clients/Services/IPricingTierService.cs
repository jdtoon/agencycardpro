namespace AgencyCardPro.Modules.Clients.Services;

/// <summary>
/// Service for managing pricing tiers.
/// </summary>
public interface IPricingTierService
{
    /// <summary>
    /// Get all pricing tiers for list display.
    /// </summary>
    Task<List<PricingTierListDto>> GetAllAsync();
    
    /// <summary>
    /// Get active pricing tiers for dropdown selection.
    /// </summary>
    Task<List<PricingTierSelectDto>> GetActiveForSelectionAsync();
    
    /// <summary>
    /// Get pricing tier by ID.
    /// </summary>
    Task<PricingTierFormDto?> GetByIdAsync(int id);
    
    /// <summary>
    /// Create a new pricing tier.
    /// </summary>
    Task<int> CreateAsync(PricingTierFormDto dto);
    
    /// <summary>
    /// Update an existing pricing tier.
    /// </summary>
    Task UpdateAsync(int id, PricingTierFormDto dto);
    
    /// <summary>
    /// Delete a pricing tier (only if no clients assigned).
    /// </summary>
    Task<bool> DeleteAsync(int id);
}
