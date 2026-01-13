using System.ComponentModel.DataAnnotations;
using AgencyCardPro.Modules.Clients.Entities;

namespace AgencyCardPro.Modules.Clients.Services;

/// <summary>
/// DTO for client list display.
/// </summary>
public class ClientListDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Company { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Country { get; set; }
    public int QuoteCount { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // B2B fields (Phase 2B)
    public ClientType ClientType { get; set; }
    public ClientStatus Status { get; set; }
    public int? CreditTermDays { get; set; }
}

/// <summary>
/// DTO for client create/edit form.
/// </summary>
public class ClientFormDto
{
    public int? Id { get; set; }
    
    [Required(ErrorMessage = "Client name is required")]
    [MaxLength(200, ErrorMessage = "Name must be 200 characters or less")]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(200, ErrorMessage = "Company must be 200 characters or less")]
    public string? Company { get; set; }
    
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [MaxLength(256, ErrorMessage = "Email must be 256 characters or less")]
    public string? Email { get; set; }
    
    [MaxLength(50, ErrorMessage = "Phone must be 50 characters or less")]
    public string? Phone { get; set; }
    
    [MaxLength(500, ErrorMessage = "Address must be 500 characters or less")]
    public string? Address { get; set; }
    
    [MaxLength(100, ErrorMessage = "Country must be 100 characters or less")]
    public string? Country { get; set; }
    
    [MaxLength(2000, ErrorMessage = "Notes must be 2000 characters or less")]
    public string? Notes { get; set; }
    
    // B2B fields (Phase 2B)
    public ClientType ClientType { get; set; } = ClientType.Individual;
    public ClientStatus Status { get; set; } = ClientStatus.Active;
    
    [Range(0, 365, ErrorMessage = "Credit term must be between 0 and 365 days")]
    public int? CreditTermDays { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "Credit limit must be positive")]
    public decimal? CreditLimit { get; set; }
    
    [MaxLength(3, ErrorMessage = "Currency code must be 3 characters")]
    public string? PreferredCurrencyCode { get; set; }
    
    // Pricing Tier (Phase 2D)
    public int? PricingTierId { get; set; }
}

/// <summary>
/// DTO for client details page with quote history.
/// </summary>
public class ClientDetailsDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Company { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Country { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedByName { get; set; }
    
    // B2B fields (Phase 2B)
    public ClientType ClientType { get; set; }
    public ClientStatus Status { get; set; }
    public int? CreditTermDays { get; set; }
    public decimal? CreditLimit { get; set; }
    public string? PreferredCurrencyCode { get; set; }
    
    // Pricing Tier (Phase 2D)
    public int? PricingTierId { get; set; }
    public string? PricingTierName { get; set; }
    
    public List<ClientQuoteDto> Quotes { get; set; } = new();
    public List<ClientContactDto> Contacts { get; set; } = new();
}

/// <summary>
/// DTO for a client's quote in the details view.
/// </summary>
public class ClientQuoteDto
{
    public int Id { get; set; }
    public required string ReferenceNumber { get; set; }
    public string Status { get; set; } = "Draft";
    public string OutputCurrency { get; set; } = "USD";
    public int RateCardCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for client selector dropdown in Quote Builder.
/// </summary>
public class ClientSelectDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Company { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    
    // Pricing Tier (Phase 2D - Quote Integration)
    public int? PricingTierId { get; set; }
    public string? PricingTierName { get; set; }
    public decimal? PricingTierDefaultMarkup { get; set; }
    
    /// <summary>Display name for dropdown (Name - Company if present)</summary>
    public string DisplayName => string.IsNullOrEmpty(Company) ? Name : $"{Name} ({Company})";
}

/// <summary>
/// Filter DTO for client list.
/// </summary>
public class ClientFilterDto
{
    public string? Search { get; set; }
    public string? Country { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>
/// Paginated result for client list.
/// </summary>
public class ClientPaginationDto
{
    public List<ClientListDto> Items { get; set; } = new();
    public int PageIndex { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
}

/// <summary>
/// DTO for displaying a client contact (Phase 2C).
/// </summary>
public class ClientContactDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public required string Name { get; set; }
    public string? Title { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool IsPrimary { get; set; }
    public bool ReceivesQuotes { get; set; }
    public bool ReceivesInvoices { get; set; }
    public bool ReceivesBookingConfirmations { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for client contact create/edit form (Phase 2C).
/// </summary>
public class ClientContactFormDto
{
    public int? Id { get; set; }
    public int ClientId { get; set; }
    
    [Required(ErrorMessage = "Contact name is required")]
    [MaxLength(200, ErrorMessage = "Name must be 200 characters or less")]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(100, ErrorMessage = "Title must be 100 characters or less")]
    public string? Title { get; set; }
    
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [MaxLength(256, ErrorMessage = "Email must be 256 characters or less")]
    public string? Email { get; set; }
    
    [MaxLength(50, ErrorMessage = "Phone must be 50 characters or less")]
    public string? Phone { get; set; }
    
    public bool IsPrimary { get; set; }
    public bool ReceivesQuotes { get; set; } = true;
    public bool ReceivesInvoices { get; set; } = true;
    public bool ReceivesBookingConfirmations { get; set; } = true;
    
    [MaxLength(1000, ErrorMessage = "Notes must be 1000 characters or less")]
    public string? Notes { get; set; }
}
