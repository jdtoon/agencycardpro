using Microsoft.AspNetCore.Identity;

namespace AgencyCardPro.Modules.Auth.Entities;

/// <summary>
/// Application user entity with granular permissions.
/// Extends ASP.NET Core Identity user.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public required string FullName { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsAdmin { get; set; } = false;
    public bool MustChangePassword { get; set; } = false;
    
    // === Granular Permissions (ignored if IsAdmin = true) ===
    
    /// <summary>Create/Edit/Delete inventory items (hotels, flights, etc.)</summary>
    public bool CanManageInventory { get; set; }
    
    /// <summary>Edit ANY rate card, not just own</summary>
    public bool CanManageAllRateCards { get; set; }
    
    /// <summary>Delete rate cards (own, or all if CanManageAllRateCards)</summary>
    public bool CanDeleteRateCards { get; set; }
    
    /// <summary>Edit ANY quote, not just own</summary>
    public bool CanManageAllQuotes { get; set; }
    
    /// <summary>Delete quotes (own, or all if CanManageAllQuotes)</summary>
    public bool CanDeleteQuotes { get; set; }
    
    /// <summary>View Settings page (master data)</summary>
    public bool CanAccessSettings { get; set; }
    
    /// <summary>Edit destinations, suppliers, room types, etc.</summary>
    public bool CanManageMasterData { get; set; }
    
    /// <summary>Create/edit/deactivate users</summary>
    public bool CanManageUsers { get; set; }
    
    /// <summary>Send emails for quotes</summary>
    public bool CanSendEmail { get; set; } = true;
    
    /// <summary>View email history for quotes</summary>
    public bool CanViewEmailHistory { get; set; } = true;
    
    /// <summary>View client database</summary>
    public bool CanViewClients { get; set; } = true;
    
    /// <summary>Create/edit/delete clients</summary>
    public bool CanManageClients { get; set; } = true;
    
    /// <summary>Create/edit/delete quote PDF templates</summary>
    public bool CanManageTemplates { get; set; } = true;
    
    // === Audit ===
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
}
