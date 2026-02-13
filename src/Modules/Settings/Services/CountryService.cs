using System.Text.Json;
using System.Text.Json.Serialization;

namespace AgencyCardPro.Modules.Settings.Services;

public interface ICountryService
{
    Task<List<CountryInfo>> GetAllCountriesAsync();
    Task<List<CountryInfo>> SearchCountriesAsync(string query);
    Task<CountryInfo?> GetCountryByCodeAsync(string code);
}

public class CountryService : ICountryService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CountryService> _logger;
    private List<CountryInfo>? _cachedCountries;
    private DateTime _cacheExpiry = DateTime.MinValue;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

    public CountryService(HttpClient httpClient, ILogger<CountryService> logger)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://restcountries.com/v3.1/");
        _logger = logger;
    }

    public async Task<List<CountryInfo>> GetAllCountriesAsync()
    {
        if (_cachedCountries != null && DateTime.UtcNow < _cacheExpiry)
        {
            return _cachedCountries;
        }

        try
        {
            var response = await _httpClient.GetAsync("all?fields=name,cca2,cca3,region,subregion,flags,capital");
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch countries from API: {StatusCode}", response.StatusCode);
                return _cachedCountries ?? GetFallbackCountries();
            }

            var json = await response.Content.ReadAsStringAsync();
            var countries = JsonSerializer.Deserialize<List<RestCountry>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (countries == null)
            {
                return _cachedCountries ?? GetFallbackCountries();
            }

            _cachedCountries = countries
                .Select(c => new CountryInfo
                {
                    Code = c.Cca2 ?? "",
                    Code3 = c.Cca3 ?? "",
                    Name = c.Name?.Common ?? "",
                    OfficialName = c.Name?.Official ?? "",
                    Region = c.Region ?? "",
                    Subregion = c.Subregion ?? "",
                    FlagUrl = c.Flags?.Svg ?? c.Flags?.Png ?? "",
                    FlagEmoji = GetFlagEmoji(c.Cca2 ?? ""),
                    Capital = c.Capital?.FirstOrDefault() ?? ""
                })
                .Where(c => !string.IsNullOrEmpty(c.Name))
                .OrderBy(c => c.Name)
                .ToList();

            _cacheExpiry = DateTime.UtcNow.Add(CacheDuration);
            
            _logger.LogInformation("Loaded {Count} countries from API", _cachedCountries.Count);
            return _cachedCountries;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching countries from API");
            return _cachedCountries ?? GetFallbackCountries();
        }
    }

    public async Task<List<CountryInfo>> SearchCountriesAsync(string query)
    {
        var countries = await GetAllCountriesAsync();
        
        if (string.IsNullOrWhiteSpace(query))
        {
            return countries.Take(20).ToList();
        }

        query = query.ToLower();
        return countries
            .Where(c => 
                c.Name.ToLower().Contains(query) ||
                c.OfficialName.ToLower().Contains(query) ||
                c.Code.ToLower().Contains(query) ||
                c.Region.ToLower().Contains(query) ||
                c.Subregion.ToLower().Contains(query))
            .Take(20)
            .ToList();
    }

    public async Task<CountryInfo?> GetCountryByCodeAsync(string code)
    {
        var countries = await GetAllCountriesAsync();
        return countries.FirstOrDefault(c => 
            c.Code.Equals(code, StringComparison.OrdinalIgnoreCase) ||
            c.Code3.Equals(code, StringComparison.OrdinalIgnoreCase));
    }

    private static string GetFlagEmoji(string countryCode)
    {
        if (string.IsNullOrEmpty(countryCode) || countryCode.Length != 2)
            return "";
            
        // Convert country code to flag emoji using regional indicator symbols
        var code = countryCode.ToUpper();
        return string.Concat(code.Select(c => char.ConvertFromUtf32(c + 0x1F1A5)));
    }

    private static List<CountryInfo> GetFallbackCountries()
    {
        // Common travel destinations as fallback
        return new List<CountryInfo>
        {
            new() { Code = "ZA", Name = "South Africa", Region = "Africa", FlagEmoji = "🇿🇦" },
            new() { Code = "AE", Name = "United Arab Emirates", Region = "Asia", FlagEmoji = "🇦🇪" },
            new() { Code = "SA", Name = "Saudi Arabia", Region = "Asia", FlagEmoji = "🇸🇦" },
            new() { Code = "EG", Name = "Egypt", Region = "Africa", FlagEmoji = "🇪🇬" },
            new() { Code = "GB", Name = "United Kingdom", Region = "Europe", FlagEmoji = "🇬🇧" },
            new() { Code = "US", Name = "United States", Region = "Americas", FlagEmoji = "🇺🇸" },
            new() { Code = "FR", Name = "France", Region = "Europe", FlagEmoji = "🇫🇷" },
            new() { Code = "IT", Name = "Italy", Region = "Europe", FlagEmoji = "🇮🇹" },
            new() { Code = "ES", Name = "Spain", Region = "Europe", FlagEmoji = "🇪🇸" },
            new() { Code = "TH", Name = "Thailand", Region = "Asia", FlagEmoji = "🇹🇭" },
            new() { Code = "TR", Name = "Turkey", Region = "Asia", FlagEmoji = "🇹🇷" },
            new() { Code = "GR", Name = "Greece", Region = "Europe", FlagEmoji = "🇬🇷" },
            new() { Code = "MV", Name = "Maldives", Region = "Asia", FlagEmoji = "🇲🇻" },
            new() { Code = "MU", Name = "Mauritius", Region = "Africa", FlagEmoji = "🇲🇺" },
            new() { Code = "KE", Name = "Kenya", Region = "Africa", FlagEmoji = "🇰🇪" },
            new() { Code = "TZ", Name = "Tanzania", Region = "Africa", FlagEmoji = "🇹🇿" },
            new() { Code = "MA", Name = "Morocco", Region = "Africa", FlagEmoji = "🇲🇦" },
            new() { Code = "IN", Name = "India", Region = "Asia", FlagEmoji = "🇮🇳" },
            new() { Code = "JP", Name = "Japan", Region = "Asia", FlagEmoji = "🇯🇵" },
            new() { Code = "AU", Name = "Australia", Region = "Oceania", FlagEmoji = "🇦🇺" }
        };
    }
}

public class CountryInfo
{
    public string Code { get; set; } = "";
    public string Code3 { get; set; } = "";
    public string Name { get; set; } = "";
    public string OfficialName { get; set; } = "";
    public string Region { get; set; } = "";
    public string Subregion { get; set; } = "";
    public string FlagUrl { get; set; } = "";
    public string FlagEmoji { get; set; } = "";
    public string Capital { get; set; } = "";
}

// DTOs for REST Countries API response
internal class RestCountry
{
    public RestCountryName? Name { get; set; }
    public string? Cca2 { get; set; }
    public string? Cca3 { get; set; }
    public string? Region { get; set; }
    public string? Subregion { get; set; }
    public RestCountryFlags? Flags { get; set; }
    public List<string>? Capital { get; set; }
}

internal class RestCountryName
{
    public string? Common { get; set; }
    public string? Official { get; set; }
}

internal class RestCountryFlags
{
    public string? Svg { get; set; }
    public string? Png { get; set; }
}
