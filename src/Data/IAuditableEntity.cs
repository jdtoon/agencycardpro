namespace AgencyCardPro.Data;

/// <summary>
/// Interface for entities that track audit information (created/modified by user).
/// </summary>
public interface IAuditableEntity
{
    string? CreatedByUserId { get; set; }
    string? ModifiedByUserId { get; set; }
    DateTime CreatedAt { get; set; }
    DateTime UpdatedAt { get; set; }
}
