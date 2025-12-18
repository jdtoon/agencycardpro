using Microsoft.AspNetCore.Identity;

namespace AgencyCardPro.Modules.Auth.Entities;

/// <summary>
/// Application user entity.
/// Extends ASP.NET Core Identity user.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public required string FullName { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsAdmin { get; set; } = false;
    public bool MustChangePassword { get; set; } = false;
    
    // === Audit ===
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
}
