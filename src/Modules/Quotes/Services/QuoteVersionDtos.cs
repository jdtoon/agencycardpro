using AgencyCardPro.Modules.Quotes.Entities;

namespace AgencyCardPro.Modules.Quotes.Services;

/// <summary>
/// DTO for displaying a version in the history list.
/// </summary>
public class QuoteVersionListItemDto
{
    public int Id { get; set; }
    public int VersionNumber { get; set; }
    public string? VersionNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedByName { get; set; }
    public bool IsCurrent { get; set; }
    
    /// <summary>Summary of rate cards in this version</summary>
    public int RateCardCount { get; set; }
    
    /// <summary>Display version label (e.g., "v1", "v2")</summary>
    public string VersionLabel => $"v{VersionNumber}";
}

/// <summary>
/// DTO for comparing two versions.
/// </summary>
public class QuoteVersionDiffDto
{
    public int QuoteId { get; set; }
    public string ReferenceNumber { get; set; } = "";
    
    // Left side (older version)
    public QuoteVersionDetailDto? OlderVersion { get; set; }
    
    // Right side (newer version)
    public QuoteVersionDetailDto? NewerVersion { get; set; }
    
    // Diff details
    public List<DiffItemDto> Changes { get; set; } = new();
    
    public bool HasChanges => Changes.Any();
}

/// <summary>
/// Detailed version information for diff view.
/// </summary>
public class QuoteVersionDetailDto
{
    public int Id { get; set; }
    public int VersionNumber { get; set; }
    public string? VersionNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedByName { get; set; }
    
    // Snapshot data
    public QuoteConfigDto? Config { get; set; }
    
    public string VersionLabel => $"v{VersionNumber}";
}

/// <summary>
/// Individual change item in a diff.
/// </summary>
public class DiffItemDto
{
    public string FieldName { get; set; } = "";
    public string Category { get; set; } = "";  // "Client", "Pricing", "Display", "Content", "RateCards"
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DiffChangeType ChangeType { get; set; }
    
    public string ChangeIcon => ChangeType switch
    {
        DiffChangeType.Added => "➕",
        DiffChangeType.Removed => "➖",
        DiffChangeType.Modified => "✏️",
        _ => "•"
    };
    
    public string ChangeBadgeClass => ChangeType switch
    {
        DiffChangeType.Added => "badge-success",
        DiffChangeType.Removed => "badge-danger",
        DiffChangeType.Modified => "badge-warning",
        _ => "badge-secondary"
    };
}

public enum DiffChangeType
{
    Added,
    Removed,
    Modified
}

/// <summary>
/// View model for version history modal.
/// </summary>
public class QuoteVersionHistoryViewModel
{
    public int QuoteId { get; set; }
    public string ReferenceNumber { get; set; } = "";
    public List<QuoteVersionListItemDto> Versions { get; set; } = new();
    public int CurrentVersionNumber { get; set; }
    
    public bool HasVersions => Versions.Any();
}

/// <summary>
/// DTO for restoring a version.
/// </summary>
public class RestoreVersionDto
{
    public int QuoteId { get; set; }
    public int VersionId { get; set; }
    public string? RestoreNotes { get; set; }
}
