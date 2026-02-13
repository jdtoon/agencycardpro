using AgencyCardPro.Data;
using AgencyCardPro.Modules.Settings.Entities;
using AgencyCardPro.Modules.Settings.Services;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Tests;

public class PricingServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly PricingService _sut;

    public PricingServiceTests()
    {
        // Create in-memory database for each test
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        SeedTestCurrencies();
        _sut = new PricingService(_db);
    }

    private void SeedTestCurrencies()
    {
        _db.Currencies.AddRange(
            new Currency { Code = "ZAR", Name = "South African Rand", Symbol = "R", ExchangeRate = 1m, IsBaseCurrency = true, RoundingRule = RoundingRule.Nearest1 },
            new Currency { Code = "USD", Name = "US Dollar", Symbol = "$", ExchangeRate = 0.055m, RoundingRule = RoundingRule.Nearest1 },
            new Currency { Code = "EUR", Name = "Euro", Symbol = "€", ExchangeRate = 0.051m, RoundingRule = RoundingRule.Nearest5 },
            new Currency { Code = "SAR", Name = "Saudi Riyal", Symbol = "﷼", ExchangeRate = 0.206m, RoundingRule = RoundingRule.None },
            new Currency { Code = "GBP", Name = "British Pound", Symbol = "£", ExchangeRate = 0.044m, RoundingRule = RoundingRule.Up10 }
        );
        _db.SaveChanges();
    }

    public void Dispose()
    {
        _db.Dispose();
    }

    // ===== ROUNDING TESTS =====

    [Theory]
    [InlineData(123.45, RoundingRule.None, 123.45)]
    [InlineData(123.45, RoundingRule.Nearest1, 123)]
    [InlineData(123.51, RoundingRule.Nearest1, 124)]
    [InlineData(123.45, RoundingRule.Nearest5, 125)]
    [InlineData(122.49, RoundingRule.Nearest5, 120)]
    [InlineData(123.45, RoundingRule.Nearest10, 120)]
    [InlineData(126.00, RoundingRule.Nearest10, 130)]
    [InlineData(123.45, RoundingRule.Nearest50, 100)]
    [InlineData(130.00, RoundingRule.Nearest50, 150)]
    [InlineData(123.45, RoundingRule.Nearest100, 100)]
    [InlineData(160.00, RoundingRule.Nearest100, 200)]
    public void ApplyRounding_NearestRules_ReturnsCorrectValue(decimal input, RoundingRule rule, decimal expected)
    {
        var result = _sut.ApplyRounding(input, rule);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(123.01, RoundingRule.Up1, 124)]
    [InlineData(123.00, RoundingRule.Up1, 123)]
    [InlineData(121.01, RoundingRule.Up5, 125)]
    [InlineData(120.00, RoundingRule.Up5, 120)]
    [InlineData(121.00, RoundingRule.Up10, 130)]
    [InlineData(120.00, RoundingRule.Up10, 120)]
    [InlineData(101.00, RoundingRule.Up100, 200)]
    [InlineData(100.00, RoundingRule.Up100, 100)]
    public void ApplyRounding_UpRules_AlwaysRoundsUp(decimal input, RoundingRule rule, decimal expected)
    {
        var result = _sut.ApplyRounding(input, rule);
        Assert.Equal(expected, result);
    }

    // ===== MARKUP TESTS =====

    [Theory]
    [InlineData(100, 0, 100)]       // No markup
    [InlineData(100, 10, 110)]      // 10% markup
    [InlineData(100, 15, 115)]      // 15% markup
    [InlineData(100, 25, 125)]      // 25% markup
    [InlineData(100, 100, 200)]     // 100% markup (double)
    [InlineData(200, 15, 230)]      // 15% on 200
    [InlineData(50.50, 10, 55.55)]  // Decimal values
    public void ApplyMarkup_ReturnsCorrectValue(decimal amount, decimal markupPercent, decimal expected)
    {
        var result = _sut.ApplyMarkup(amount, markupPercent);
        Assert.Equal(expected, result);
    }

    // ===== CONVERSION RATE TESTS =====

    [Fact]
    public void GetConversionRate_SameCurrency_ReturnsOne()
    {
        var rate = _sut.GetConversionRate("USD", "USD");
        Assert.Equal(1m, rate);
    }

    [Fact]
    public void GetConversionRate_UnknownCurrency_ReturnsOne()
    {
        var rate = _sut.GetConversionRate("XXX", "USD");
        Assert.Equal(1m, rate);
    }

    [Fact]
    public void GetConversionRate_ZarToUsd_ReturnsCorrectRate()
    {
        // ZAR = 1 (base), USD = 0.055
        // 1 ZAR = 0.055 USD
        var rate = _sut.GetConversionRate("ZAR", "USD");
        Assert.Equal(0.055m, rate);
    }

    [Fact]
    public void GetConversionRate_UsdToZar_ReturnsCorrectRate()
    {
        // To convert USD to ZAR: rate = ZAR.rate / USD.rate = 1 / 0.055 ≈ 18.18
        var rate = _sut.GetConversionRate("USD", "ZAR");
        Assert.Equal(1m / 0.055m, rate);
    }

    [Fact]
    public void GetConversionRate_CrossCurrency_ReturnsCorrectRate()
    {
        // USD to EUR: EUR.rate / USD.rate = 0.051 / 0.055 ≈ 0.927
        var rate = _sut.GetConversionRate("USD", "EUR");
        Assert.Equal(0.051m / 0.055m, rate);
    }

    // ===== FULL PIPELINE TESTS =====

    [Fact]
    public void ConvertAndMarkup_FullPipeline_AppliesAllSteps()
    {
        // 100 ZAR to USD with 10% markup
        // Step 1: Convert 100 ZAR → 5.50 USD (rate 0.055)
        // Step 2: Apply 10% markup → 6.05 USD
        // Step 3: Round to nearest 1 (USD rule) → 6 USD
        var result = _sut.ConvertAndMarkup(100m, "ZAR", "USD", 10m);
        Assert.Equal(6m, result);
    }

    [Fact]
    public void ConvertAndMarkup_SameCurrency_OnlyAppliesMarkupAndRounding()
    {
        // 100 ZAR to ZAR with 15% markup
        // Step 1: Convert (same) → 100 ZAR
        // Step 2: Apply 15% markup → 115 ZAR
        // Step 3: Round to nearest 1 (ZAR rule) → 115 ZAR
        var result = _sut.ConvertAndMarkup(100m, "ZAR", "ZAR", 15m);
        Assert.Equal(115m, result);
    }

    [Fact]
    public void ConvertAndMarkup_WithNoRounding_PreservesDecimals()
    {
        // 100 USD to SAR (SAR has RoundingRule.None)
        // USD rate = 0.055, SAR rate = 0.206
        // Convert: 100 * (0.206 / 0.055) = 374.545...
        // Markup 10%: 374.545 * 1.1 = 412.00
        // No rounding: 412.00
        var result = _sut.ConvertAndMarkup(100m, "USD", "SAR", 10m);
        
        // Calculate expected
        var rate = 0.206m / 0.055m;
        var converted = 100m * rate;
        var markedUp = converted * 1.1m;
        
        Assert.Equal(markedUp, result);
    }

    [Fact]
    public void ConvertAndMarkup_ZeroMarkup_OnlyConvertsAndRounds()
    {
        // 1000 ZAR to EUR with 0% markup
        // Convert: 1000 * 0.051 = 51 EUR
        // Markup: 51 * 1.0 = 51
        // Round to nearest 5: 50
        var result = _sut.ConvertAndMarkup(1000m, "ZAR", "EUR", 0m);
        Assert.Equal(50m, result);
    }

    [Fact]
    public void ConvertAndMarkup_ToGbp_RoundsUp()
    {
        // GBP has RoundingRule.Up10
        // 1000 ZAR to GBP with 15% markup
        // Convert: 1000 * 0.044 = 44 GBP
        // Markup: 44 * 1.15 = 50.6 GBP
        // Round up to 10: 60 GBP
        var result = _sut.ConvertAndMarkup(1000m, "ZAR", "GBP", 15m);
        Assert.Equal(60m, result);
    }

    // ===== EDGE CASES =====

    [Fact]
    public void ConvertAndMarkup_ZeroAmount_ReturnsZero()
    {
        var result = _sut.ConvertAndMarkup(0m, "ZAR", "USD", 15m);
        Assert.Equal(0m, result);
    }

    [Fact]
    public void ConvertAndMarkup_UnknownFromCurrency_TreatsAsOneToOne()
    {
        // Unknown currency falls back to rate 1
        var result = _sut.ConvertAndMarkup(100m, "XXX", "USD", 10m);
        // 100 * 1 * 1.1 = 110, rounded to nearest 1 = 110
        Assert.Equal(110m, result);
    }

    [Fact]
    public void ConvertAndMarkup_UnknownToCurrency_TreatsAsOneToOne()
    {
        var result = _sut.ConvertAndMarkup(100m, "ZAR", "XXX", 10m);
        // Falls back, no rounding rule found = None
        Assert.Equal(110m, result);
    }

    [Fact]
    public void GetCurrency_ValidCode_ReturnsCurrency()
    {
        var currency = _sut.GetCurrency("USD");
        Assert.NotNull(currency);
        Assert.Equal("US Dollar", currency.Name);
        Assert.Equal("$", currency.Symbol);
    }

    [Fact]
    public void GetCurrency_InvalidCode_ReturnsNull()
    {
        var currency = _sut.GetCurrency("XXX");
        Assert.Null(currency);
    }
}
