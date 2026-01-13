using AgencyCardPro.Data;
using AgencyCardPro.Modules.Clients.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Clients.Services;

/// <summary>
/// Service interface for client operations.
/// </summary>
public interface IClientService
{
    /// <summary>Get paginated list of clients with optional filtering.</summary>
    Task<ClientPaginationDto> GetPaginatedAsync(ClientFilterDto filter);
    
    /// <summary>Get client by ID.</summary>
    Task<Client?> GetByIdAsync(int id);
    
    /// <summary>Get client details including quote history.</summary>
    Task<ClientDetailsDto?> GetDetailsAsync(int id);
    
    /// <summary>Get client form data for editing.</summary>
    Task<ClientFormDto?> GetFormDataAsync(int id);
    
    /// <summary>Get all clients for dropdown selector.</summary>
    Task<List<ClientSelectDto>> GetForSelectAsync(string? search = null);
    
    /// <summary>Get all unique countries for filtering.</summary>
    Task<List<string>> GetCountriesAsync();
    
    /// <summary>Create a new client.</summary>
    Task<Client> CreateAsync(ClientFormDto dto);
    
    /// <summary>Update an existing client.</summary>
    Task<Client> UpdateAsync(int id, ClientFormDto dto);
    
    /// <summary>Delete a client.</summary>
    Task DeleteAsync(int id);
    
    /// <summary>Check if a client with the same email exists.</summary>
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
}

/// <summary>
/// Client service implementation.
/// </summary>
public class ClientService : IClientService
{
    private readonly AppDbContext _db;

    public ClientService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ClientPaginationDto> GetPaginatedAsync(ClientFilterDto filter)
    {
        var query = _db.Clients.AsQueryable();

        // Search filter
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.ToLower();
            query = query.Where(c => 
                c.Name.ToLower().Contains(term) ||
                (c.Company != null && c.Company.ToLower().Contains(term)) ||
                (c.Email != null && c.Email.ToLower().Contains(term)) ||
                (c.Phone != null && c.Phone.ToLower().Contains(term)));
        }

        // Country filter
        if (!string.IsNullOrWhiteSpace(filter.Country))
        {
            query = query.Where(c => c.Country == filter.Country);
        }

        // Ensure valid page size
        if (filter.PageSize < 5) filter.PageSize = 5;
        if (filter.PageSize > 100) filter.PageSize = 100;

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);
        
        // Ensure valid page
        if (filter.Page < 1) filter.Page = 1;
        if (filter.Page > totalPages && totalPages > 0) filter.Page = totalPages;

        var items = await query
            .OrderByDescending(c => c.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(c => new ClientListDto
            {
                Id = c.Id,
                Name = c.Name,
                Company = c.Company,
                Email = c.Email,
                Phone = c.Phone,
                Country = c.Country,
                QuoteCount = c.Quotes.Count,
                CreatedAt = c.CreatedAt,
                ClientType = c.ClientType,
                Status = c.Status,
                CreditTermDays = c.CreditTermDays
            })
            .ToListAsync();

        return new ClientPaginationDto
        {
            Items = items,
            PageIndex = filter.Page,
            TotalPages = totalPages,
            TotalCount = totalCount
        };
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        return await _db.Clients.FindAsync(id);
    }

    public async Task<ClientDetailsDto?> GetDetailsAsync(int id)
    {
        return await _db.Clients
            .Where(c => c.Id == id)
            .Select(c => new ClientDetailsDto
            {
                Id = c.Id,
                Name = c.Name,
                Company = c.Company,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                Country = c.Country,
                Notes = c.Notes,
                CreatedAt = c.CreatedAt,
                CreatedByName = c.CreatedBy != null ? c.CreatedBy.FullName : null,
                ClientType = c.ClientType,
                Status = c.Status,
                CreditTermDays = c.CreditTermDays,
                CreditLimit = c.CreditLimit,
                PreferredCurrencyCode = c.PreferredCurrencyCode,
                PricingTierId = c.PricingTierId,
                PricingTierName = c.PricingTier != null ? c.PricingTier.Name : null,
                Quotes = c.Quotes
                    .OrderByDescending(q => q.CreatedAt)
                    .Select(q => new ClientQuoteDto
                    {
                        Id = q.Id,
                        ReferenceNumber = q.ReferenceNumber,
                        Status = q.Status.ToString(),
                        OutputCurrency = q.OutputCurrency,
                        RateCardCount = q.QuoteRateCards.Count,
                        CreatedAt = q.CreatedAt
                    })
                    .ToList(),
                Contacts = c.Contacts
                    .OrderByDescending(ct => ct.IsPrimary)
                    .ThenBy(ct => ct.Name)
                    .Select(ct => new ClientContactDto
                    {
                        Id = ct.Id,
                        ClientId = ct.ClientId,
                        Name = ct.Name,
                        Title = ct.Title,
                        Email = ct.Email,
                        Phone = ct.Phone,
                        IsPrimary = ct.IsPrimary,
                        ReceivesQuotes = ct.ReceivesQuotes,
                        ReceivesInvoices = ct.ReceivesInvoices,
                        ReceivesBookingConfirmations = ct.ReceivesBookingConfirmations,
                        Notes = ct.Notes,
                        CreatedAt = ct.CreatedAt
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ClientFormDto?> GetFormDataAsync(int id)
    {
        return await _db.Clients
            .Where(c => c.Id == id)
            .Select(c => new ClientFormDto
            {
                Id = c.Id,
                Name = c.Name,
                Company = c.Company,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                Country = c.Country,
                Notes = c.Notes,
                ClientType = c.ClientType,
                Status = c.Status,
                CreditTermDays = c.CreditTermDays,
                CreditLimit = c.CreditLimit,
                PreferredCurrencyCode = c.PreferredCurrencyCode,
                PricingTierId = c.PricingTierId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<ClientSelectDto>> GetForSelectAsync(string? search = null)
    {
        var query = _db.Clients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(term) ||
                (c.Company != null && c.Company.ToLower().Contains(term)) ||
                (c.Email != null && c.Email.ToLower().Contains(term)));
        }

        return await query
            .OrderBy(c => c.Name)
            .Take(50)
            .Select(c => new ClientSelectDto
            {
                Id = c.Id,
                Name = c.Name,
                Company = c.Company,
                Email = c.Email,
                Phone = c.Phone,
                PricingTierId = c.PricingTierId,
                PricingTierName = c.PricingTier != null ? c.PricingTier.Name : null,
                PricingTierDefaultMarkup = c.PricingTier != null ? c.PricingTier.DefaultMarkupPercentage : null
            })
            .ToListAsync();
    }

    public async Task<List<string>> GetCountriesAsync()
    {
        return await _db.Clients
            .Where(c => c.Country != null && c.Country != "")
            .Select(c => c.Country!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
    }

    public async Task<Client> CreateAsync(ClientFormDto dto)
    {
        var client = new Client
        {
            Name = dto.Name.Trim(),
            Company = dto.Company?.Trim(),
            Email = dto.Email?.Trim(),
            Phone = dto.Phone?.Trim(),
            Address = dto.Address?.Trim(),
            Country = dto.Country?.Trim(),
            Notes = dto.Notes?.Trim(),
            ClientType = dto.ClientType,
            Status = dto.Status,
            CreditTermDays = dto.CreditTermDays,
            CreditLimit = dto.CreditLimit,
            PreferredCurrencyCode = dto.PreferredCurrencyCode?.Trim(),
            PricingTierId = dto.PricingTierId
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        return client;
    }

    public async Task<Client> UpdateAsync(int id, ClientFormDto dto)
    {
        var client = await _db.Clients.FindAsync(id)
            ?? throw new InvalidOperationException($"Client {id} not found");

        client.Name = dto.Name.Trim();
        client.Company = dto.Company?.Trim();
        client.Email = dto.Email?.Trim();
        client.Phone = dto.Phone?.Trim();
        client.Address = dto.Address?.Trim();
        client.Country = dto.Country?.Trim();
        client.Notes = dto.Notes?.Trim();
        client.ClientType = dto.ClientType;
        client.Status = dto.Status;
        client.CreditTermDays = dto.CreditTermDays;
        client.CreditLimit = dto.CreditLimit;
        client.PreferredCurrencyCode = dto.PreferredCurrencyCode?.Trim();
        client.PricingTierId = dto.PricingTierId;

        await _db.SaveChangesAsync();
        return client;
    }

    public async Task DeleteAsync(int id)
    {
        var client = await _db.Clients.FindAsync(id)
            ?? throw new InvalidOperationException($"Client {id} not found");

        // Clear client reference from quotes (don't cascade delete quotes)
        await _db.Quotes
            .Where(q => q.ClientId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(q => q.ClientId, (int?)null));

        _db.Clients.Remove(client);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        var normalizedEmail = email.Trim().ToLower();
        var query = _db.Clients.Where(c => c.Email != null && c.Email.ToLower() == normalizedEmail);
        
        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
