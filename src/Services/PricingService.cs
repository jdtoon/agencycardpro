using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Services;

/// <summary>
/// Unified pricing service for currency conversion, markup, and rounding.
/// Formula: SellingPrice = ApplyRounding((CostPrice × ConversionRate) × (1 + Markup%), OutputCurrency.RoundingRule)
/// </summary>
public interface IPricingService
{
    /// <summary>
    /// Converts an amount from contract currency to output currency, applies markup, and rounds per output currency rules.
    /// </summary>
    /// <param name="costPrice">The cost price in the contract/input currency</param>
    /// <param name="fromCurrencyCode">The contract currency code (e.g., "SAR")</param>
    /// <param name="toCurrencyCode">The output currency code (e.g., "USD")</param>
    /// <param name="markupPercent">The markup percentage to apply (e.g., 15 for 15%)</param>
    /// <returns>The selling price after conversion, markup, and rounding</returns>
    decimal ConvertAndMarkup(decimal costPrice, string fromCurrencyCode, string toCurrencyCode, decimal markupPercent);
    
    /// <summary>
    /// Gets the conversion rate between two currencies.
    /// </summary>
    decimal GetConversionRate(string fromCurrencyCode, string toCurrencyCode);
    
    /// <summary>
    /// Applies markup percentage to an amount.
    /// </summary>
    decimal ApplyMarkup(decimal amount, decimal markupPercent);
    
    /// <summary>
    /// Applies rounding rule to an amount.
    /// </summary>
    decimal ApplyRounding(decimal amount, RoundingRule rule);
    
    /// <summary>
    /// Gets currency details by code.
    /// </summary>
    Currency? GetCurrency(string currencyCode);
}

public class PricingService : IPricingService
{
    private readonly AppDbContext _db;
    private Dictionary<string, Currency>? _currencyCache;

    public PricingService(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Full pricing pipeline: Convert → Markup → Round
    /// </summary>
    public decimal ConvertAndMarkup(decimal costPrice, string fromCurrencyCode, string toCurrencyCode, decimal markupPercent)
    {
        // Step 1: Convert currency
        var conversionRate = GetConversionRate(fromCurrencyCode, toCurrencyCode);
        var convertedPrice = costPrice * conversionRate;
        
        // Step 2: Apply markup
        var markedUpPrice = ApplyMarkup(convertedPrice, markupPercent);
        
        // Step 3: Apply rounding based on output currency rules
        var outputCurrency = GetCurrency(toCurrencyCode);
        var roundingRule = outputCurrency?.RoundingRule ?? RoundingRule.None;
        
        return ApplyRounding(markedUpPrice, roundingRule);
    }

    public decimal GetConversionRate(string fromCurrencyCode, string toCurrencyCode)
    {
        if (fromCurrencyCode == toCurrencyCode) return 1m;
        
        EnsureCurrencyCache();
        
        if (!_currencyCache!.TryGetValue(fromCurrencyCode, out var fromCurrency))
        {
            // Fallback: no conversion if source currency not found
            return 1m;
        }
        
        if (!_currencyCache.TryGetValue(toCurrencyCode, out var toCurrency))
        {
            // Fallback: no conversion if target currency not found
            return 1m;
        }
        
        // Convert: from → base → to
        // If SAR is base (rate=1), USD has rate=0.27
        // To convert 100 SAR to USD: 100 / 1 * 0.27 = 27 USD
        // To convert 100 USD to SAR: 100 / 0.27 * 1 = 370 SAR
        if (fromCurrency.ExchangeRate == 0) return 1m;
        
        return toCurrency.ExchangeRate / fromCurrency.ExchangeRate;
    }

    public decimal ApplyMarkup(decimal amount, decimal markupPercent)
    {
        return amount * (1 + markupPercent / 100);
    }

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

    public Currency? GetCurrency(string currencyCode)
    {
        EnsureCurrencyCache();
        _currencyCache!.TryGetValue(currencyCode, out var currency);
        return currency;
    }

    private void EnsureCurrencyCache()
    {
        if (_currencyCache == null)
        {
            _currencyCache = _db.Currencies
                .AsNoTracking()
                .ToDictionary(c => c.Code, c => c);
        }
    }
}
