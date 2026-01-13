using AgencyCardPro.Data;
using AgencyCardPro.Modules.Clients.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Clients.Services;

/// <summary>
/// Service interface for client contact operations.
/// </summary>
public interface IClientContactService
{
    /// <summary>Get contact by ID.</summary>
    Task<ClientContact?> GetByIdAsync(int id);
    
    /// <summary>Get all contacts for a client.</summary>
    Task<List<ClientContactDto>> GetForClientAsync(int clientId);
    
    /// <summary>Get contact form data for editing.</summary>
    Task<ClientContactFormDto?> GetFormDataAsync(int id);
    
    /// <summary>Create a new contact.</summary>
    Task<ClientContact> CreateAsync(ClientContactFormDto dto);
    
    /// <summary>Update an existing contact.</summary>
    Task<ClientContact> UpdateAsync(int id, ClientContactFormDto dto);
    
    /// <summary>Delete a contact.</summary>
    Task DeleteAsync(int id);
}

/// <summary>
/// Client contact service implementation.
/// </summary>
public class ClientContactService : IClientContactService
{
    private readonly AppDbContext _db;

    public ClientContactService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ClientContact?> GetByIdAsync(int id)
    {
        return await _db.ClientContacts.FindAsync(id);
    }

    public async Task<List<ClientContactDto>> GetForClientAsync(int clientId)
    {
        return await _db.ClientContacts
            .Where(c => c.ClientId == clientId)
            .OrderByDescending(c => c.IsPrimary)
            .ThenBy(c => c.Name)
            .Select(c => new ClientContactDto
            {
                Id = c.Id,
                ClientId = c.ClientId,
                Name = c.Name,
                Title = c.Title,
                Email = c.Email,
                Phone = c.Phone,
                IsPrimary = c.IsPrimary,
                ReceivesQuotes = c.ReceivesQuotes,
                ReceivesInvoices = c.ReceivesInvoices,
                ReceivesBookingConfirmations = c.ReceivesBookingConfirmations,
                Notes = c.Notes,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<ClientContactFormDto?> GetFormDataAsync(int id)
    {
        return await _db.ClientContacts
            .Where(c => c.Id == id)
            .Select(c => new ClientContactFormDto
            {
                Id = c.Id,
                ClientId = c.ClientId,
                Name = c.Name,
                Title = c.Title,
                Email = c.Email,
                Phone = c.Phone,
                IsPrimary = c.IsPrimary,
                ReceivesQuotes = c.ReceivesQuotes,
                ReceivesInvoices = c.ReceivesInvoices,
                ReceivesBookingConfirmations = c.ReceivesBookingConfirmations,
                Notes = c.Notes
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ClientContact> CreateAsync(ClientContactFormDto dto)
    {
        var contact = new ClientContact
        {
            ClientId = dto.ClientId,
            Name = dto.Name.Trim(),
            Title = dto.Title?.Trim(),
            Email = dto.Email?.Trim(),
            Phone = dto.Phone?.Trim(),
            IsPrimary = dto.IsPrimary,
            ReceivesQuotes = dto.ReceivesQuotes,
            ReceivesInvoices = dto.ReceivesInvoices,
            ReceivesBookingConfirmations = dto.ReceivesBookingConfirmations,
            Notes = dto.Notes?.Trim()
        };

        // If marking as primary, unmark all other contacts for this client
        if (contact.IsPrimary)
        {
            await UnmarkOtherPrimaryContactsAsync(contact.ClientId);
        }

        _db.ClientContacts.Add(contact);
        await _db.SaveChangesAsync();
        return contact;
    }

    public async Task<ClientContact> UpdateAsync(int id, ClientContactFormDto dto)
    {
        var contact = await _db.ClientContacts.FindAsync(id)
            ?? throw new InvalidOperationException($"Contact {id} not found");

        contact.Name = dto.Name.Trim();
        contact.Title = dto.Title?.Trim();
        contact.Email = dto.Email?.Trim();
        contact.Phone = dto.Phone?.Trim();
        contact.IsPrimary = dto.IsPrimary;
        contact.ReceivesQuotes = dto.ReceivesQuotes;
        contact.ReceivesInvoices = dto.ReceivesInvoices;
        contact.ReceivesBookingConfirmations = dto.ReceivesBookingConfirmations;
        contact.Notes = dto.Notes?.Trim();

        // If marking as primary, unmark all other contacts for this client
        if (contact.IsPrimary)
        {
            await UnmarkOtherPrimaryContactsAsync(contact.ClientId, excludeId: id);
        }

        await _db.SaveChangesAsync();
        return contact;
    }

    public async Task DeleteAsync(int id)
    {
        var contact = await _db.ClientContacts.FindAsync(id)
            ?? throw new InvalidOperationException($"Contact {id} not found");

        _db.ClientContacts.Remove(contact);
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Ensures only one primary contact per client by unmarking others.
    /// </summary>
    private async Task UnmarkOtherPrimaryContactsAsync(int clientId, int? excludeId = null)
    {
        var query = _db.ClientContacts.Where(c => c.ClientId == clientId && c.IsPrimary);
        
        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        var contactsToUnmark = await query.ToListAsync();
        foreach (var contact in contactsToUnmark)
        {
            contact.IsPrimary = false;
        }
        
        if (contactsToUnmark.Any())
        {
            await _db.SaveChangesAsync();
        }
    }
}
