using AgencyCardPro.Data;
using AgencyCardPro.Modules.Clients.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Clients.Services;

/// <summary>
/// Service implementation for managing pricing tiers.
/// </summary>
public class PricingTierService : IPricingTierService
{
    private readonly AppDbContext _db;

    public PricingTierService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<PricingTierListDto>> GetAllAsync()
    {
        return await _db.PricingTiers
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .Select(x => new PricingTierListDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                DefaultMarkupPercentage = x.DefaultMarkupPercentage,
                IsActive = x.IsActive,
                ClientCount = x.Clients.Count
            })
            .ToListAsync();
    }

    public async Task<List<PricingTierSelectDto>> GetActiveForSelectionAsync()
    {
        return await _db.PricingTiers
            .Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .Select(x => new PricingTierSelectDto
            {
                Id = x.Id,
                Name = x.Name,
                DefaultMarkupPercentage = x.DefaultMarkupPercentage
            })
            .ToListAsync();
    }

    public async Task<PricingTierFormDto?> GetByIdAsync(int id)
    {
        var tier = await _db.PricingTiers.FindAsync(id);
        if (tier == null) return null;

        return new PricingTierFormDto
        {
            Id = tier.Id,
            Name = tier.Name,
            Description = tier.Description,
            DefaultMarkupPercentage = tier.DefaultMarkupPercentage,
            IsActive = tier.IsActive,
            SortOrder = tier.SortOrder
        };
    }

    public async Task<int> CreateAsync(PricingTierFormDto dto)
    {
        var tier = new PricingTier
        {
            Name = dto.Name,
            Description = dto.Description,
            DefaultMarkupPercentage = dto.DefaultMarkupPercentage,
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder
        };

        _db.PricingTiers.Add(tier);
        await _db.SaveChangesAsync();
        return tier.Id;
    }

    public async Task UpdateAsync(int id, PricingTierFormDto dto)
    {
        var tier = await _db.PricingTiers.FindAsync(id);
        if (tier == null) throw new InvalidOperationException($"Pricing tier {id} not found");

        tier.Name = dto.Name;
        tier.Description = dto.Description;
        tier.DefaultMarkupPercentage = dto.DefaultMarkupPercentage;
        tier.IsActive = dto.IsActive;
        tier.SortOrder = dto.SortOrder;

        await _db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tier = await _db.PricingTiers
            .Include(x => x.Clients)
            .FirstOrDefaultAsync(x => x.Id == id);
        
        if (tier == null) return false;
        
        // Don't allow deletion if clients are assigned
        if (tier.Clients.Any())
            throw new InvalidOperationException($"Cannot delete pricing tier '{tier.Name}' because {tier.Clients.Count} client(s) are assigned to it");

        _db.PricingTiers.Remove(tier);
        await _db.SaveChangesAsync();
        return true;
    }
}
