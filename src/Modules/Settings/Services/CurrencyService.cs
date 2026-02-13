using System.Text.Json;
using AgencyCardPro.Data;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Settings.Services;

/// <summary>
/// Service for fetching and updating currency exchange rates from external API.
/// For pricing calculations (conversion, markup, rounding), use IPricingService.
/// </summary>
public interface ICurrencyService
{
    /// <summary>
    /// Fetches latest exchange rates from Frankfurter API.
    /// </summary>
    Task<Dictionary<string, decimal>?> FetchLatestRatesAsync(string baseCurrency = "USD");
    
    /// <summary>
    /// Updates all currencies in database with latest rates from API.
    /// Returns count of currencies updated.
    /// </summary>
    Task<int> UpdateRatesFromApiAsync();
}

public class CurrencyService : ICurrencyService
{
    private readonly AppDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly ILogger<CurrencyService> _logger;
    
    // Using Frankfurter API - free, no API key required, reliable
    private const string ApiBaseUrl = "https://api.frankfurter.app";

    public CurrencyService(AppDbContext context, HttpClient httpClient, ILogger<CurrencyService> logger)
    {
        _context = context;
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// Fetches latest exchange rates from Frankfurter API
    /// </summary>
    public async Task<Dictionary<string, decimal>?> FetchLatestRatesAsync(string baseCurrency = "USD")
    {
        try
        {
            var url = $"{ApiBaseUrl}/latest?from={baseCurrency}";
            var response = await _httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch currency rates: {StatusCode}", response.StatusCode);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<FrankfurterResponse>(json, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });

            if (data?.Rates == null)
            {
                _logger.LogWarning("Invalid response from currency API");
                return null;
            }

            // Add the base currency with rate 1
            var rates = new Dictionary<string, decimal>(data.Rates)
            {
                [baseCurrency] = 1m
            };

            return rates;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching currency rates from API");
            return null;
        }
    }

    /// <summary>
    /// Updates all currencies in database with latest rates from API
    /// Returns count of currencies updated
    /// </summary>
    public async Task<int> UpdateRatesFromApiAsync()
    {
        // Find base currency
        var baseCurrency = await _context.Currencies
            .FirstOrDefaultAsync(c => c.IsBaseCurrency);
            
        if (baseCurrency == null)
        {
            _logger.LogWarning("No base currency configured");
            return 0;
        }

        var rates = await FetchLatestRatesAsync(baseCurrency.Code);
        if (rates == null) return 0;

        var currencies = await _context.Currencies.ToListAsync();
        var updated = 0;

        foreach (var currency in currencies)
        {
            if (rates.TryGetValue(currency.Code, out var rate))
            {
                currency.ExchangeRate = rate;
                currency.LastApiUpdate = DateTime.UtcNow;
                updated++;
            }
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated {Count} currency rates from API", updated);
        
        return updated;
    }
}

// Response model for Frankfurter API
public class FrankfurterResponse
{
    public string? Base { get; set; }
    public string? Date { get; set; }
    public Dictionary<string, decimal>? Rates { get; set; }
}
