using System.Text.Json;
using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Services;

public interface ICurrencyService
{
    Task<Dictionary<string, decimal>?> FetchLatestRatesAsync(string baseCurrency = "USD");
    Task<int> UpdateRatesFromApiAsync();
    decimal Convert(decimal amount, string fromCurrency, string toCurrency);
    decimal ApplyMarkup(decimal amount, decimal markupPercent);
    decimal ApplyRounding(decimal amount, RoundingRule rule);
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

    /// <summary>
    /// Converts an amount from one currency to another using stored rates
    /// </summary>
    public decimal Convert(decimal amount, string fromCurrency, string toCurrency)
    {
        if (fromCurrency == toCurrency) return amount;

        var currencies = _context.Currencies
            .Where(c => c.Code == fromCurrency || c.Code == toCurrency)
            .ToDictionary(c => c.Code);

        if (!currencies.TryGetValue(fromCurrency, out var from) || 
            !currencies.TryGetValue(toCurrency, out var to))
        {
            throw new InvalidOperationException($"Currency not found: {fromCurrency} or {toCurrency}");
        }

        // Convert to base currency, then to target
        var inBase = amount / from.ExchangeRate;
        return inBase * to.ExchangeRate;
    }

    /// <summary>
    /// Applies markup percentage to an amount
    /// </summary>
    public decimal ApplyMarkup(decimal amount, decimal markupPercent)
    {
        return amount * (1 + markupPercent / 100);
    }

    /// <summary>
    /// Applies rounding rule to an amount
    /// </summary>
    public decimal ApplyRounding(decimal amount, RoundingRule rule)
    {
        return rule switch
        {
            RoundingRule.None => amount,
            RoundingRule.Nearest1 => Math.Round(amount, 0, MidpointRounding.AwayFromZero),
            RoundingRule.Nearest5 => Math.Round(amount / 5) * 5,
            RoundingRule.Nearest10 => Math.Round(amount / 10) * 10,
            RoundingRule.Nearest50 => Math.Round(amount / 50) * 50,
            RoundingRule.Nearest100 => Math.Round(amount / 100) * 100,
            RoundingRule.Up1 => Math.Ceiling(amount),
            RoundingRule.Up5 => Math.Ceiling(amount / 5) * 5,
            RoundingRule.Up10 => Math.Ceiling(amount / 10) * 10,
            RoundingRule.Up100 => Math.Ceiling(amount / 100) * 100,
            _ => amount
        };
    }
}

// Response model for Frankfurter API
public class FrankfurterResponse
{
    public string? Base { get; set; }
    public string? Date { get; set; }
    public Dictionary<string, decimal>? Rates { get; set; }
}
