using AgencyCardPro.Data;
using AgencyCardPro.Modules.Branding.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Quotes.Services;

/// <summary>
/// Service for generating sequential quote reference numbers.
/// Uses agency settings for format and sequence tracking.
/// </summary>
public interface IQuoteNumberingService
{
    /// <summary>
    /// Generates and reserves the next quote reference number.
    /// Thread-safe with optimistic concurrency.
    /// </summary>
    Task<string> GenerateNextReferenceAsync();
    
    /// <summary>
    /// Previews the next reference number without reserving it.
    /// </summary>
    Task<string> PreviewNextReferenceAsync();
    
    /// <summary>
    /// Gets the current sequence number (for display in settings).
    /// </summary>
    Task<int> GetCurrentSequenceAsync();
    
    /// <summary>
    /// Sets the next sequence number (admin override).
    /// </summary>
    Task SetNextSequenceAsync(int sequence);
}

public class QuoteNumberingService : IQuoteNumberingService
{
    private readonly AppDbContext _db;
    private static readonly SemaphoreSlim _lock = new(1, 1);
    private const int MaxRetries = 100; // Safety limit to prevent infinite loops

    public QuoteNumberingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<string> GenerateNextReferenceAsync()
    {
        // Use semaphore to prevent race conditions
        await _lock.WaitAsync();
        try
        {
            var settings = await GetOrCreateSettingsAsync();
            
            // Generate reference numbers until we find one that doesn't exist
            // This handles cases where old quotes have conflicting reference numbers
            string reference;
            var attempts = 0;
            
            do
            {
                reference = settings.GenerateNextQuoteReference();
                attempts++;
                
                if (attempts > MaxRetries)
                {
                    throw new InvalidOperationException(
                        $"Unable to generate unique quote reference after {MaxRetries} attempts. " +
                        "Please check the quote numbering settings or manually set a higher sequence number.");
                }
            }
            while (await _db.Quotes.AnyAsync(q => q.ReferenceNumber == reference));
            
            settings.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return reference;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<string> PreviewNextReferenceAsync()
    {
        var settings = await GetOrCreateSettingsAsync();
        return settings.PreviewNextQuoteReference();
    }

    public async Task<int> GetCurrentSequenceAsync()
    {
        var settings = await GetOrCreateSettingsAsync();
        return settings.NextQuoteSequence;
    }

    public async Task SetNextSequenceAsync(int sequence)
    {
        await _lock.WaitAsync();
        try
        {
            var settings = await GetOrCreateSettingsAsync();
            settings.NextQuoteSequence = Math.Max(1, sequence);
            settings.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<AgencySettings> GetOrCreateSettingsAsync()
    {
        var settings = await _db.AgencySettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new AgencySettings();
            _db.AgencySettings.Add(settings);
            await _db.SaveChangesAsync();
        }
        return settings;
    }
}
