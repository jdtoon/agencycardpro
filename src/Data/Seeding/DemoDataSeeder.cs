using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Email.Services;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Quotes.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Data.Seeding;

/// <summary>
/// Seeds demo data for development/testing purposes.
/// Controlled by appsettings "SeedDemoData" flag.
/// </summary>
public class DemoDataSeeder
{
    private readonly AppDbContext _db;
    private readonly ILogger<DemoDataSeeder> _logger;

    private const string SeedVersionKey = "DevSeedDataVersion";
    private const string SeedVersionValue = "2025-12-19-v1";

    public DemoDataSeeder(AppDbContext db, ILogger<DemoDataSeeder> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        var existingVersion = await _db.SystemSettings
            .AsNoTracking()
            .Where(s => s.Key == SeedVersionKey)
            .Select(s => s.Value)
            .FirstOrDefaultAsync();

        if (existingVersion == SeedVersionValue)
        {
            _logger.LogInformation("Demo data already seeded (version {Version}), skipping", SeedVersionValue);
            return;
        }

        _logger.LogInformation("Seeding demo data (version {Version})...", SeedVersionValue);

        await SeedPricingTiersAsync();
        await SeedDestinationsAsync();
        await SeedSuppliersAsync();
        await SeedInventoryItemsAsync();
        await SeedRateCardsAsync();
        await SeedClientsAndQuotesAsync();

        await UpsertSystemSettingAsync(SeedVersionKey, SeedVersionValue);
        await _db.SaveChangesAsync();

        _logger.LogInformation(
            "Demo data seeded successfully: {Destinations} destinations, {Suppliers} suppliers, {Inventory} inventory items, {RateCards} rate cards, {Clients} clients, {Quotes} quotes",
            await _db.Destinations.CountAsync(),
            await _db.Suppliers.CountAsync(),
            await _db.InventoryItems.CountAsync(),
            await _db.RateCards.CountAsync(),
            await _db.Clients.CountAsync(),
            await _db.Quotes.CountAsync());
    }

    private async Task SeedPricingTiersAsync()
    {
        // Seed pricing tiers for B2B pricing (Phase 2D)
        var tiers = new[]
        {
            new PricingTier 
            { 
                Name = "Standard Agent", 
                Description = "Default tier for travel agents and tour operators",
                DefaultMarkupPercentage = 15m, 
                IsActive = true, 
                SortOrder = 1 
            },
            new PricingTier 
            { 
                Name = "VIP Partner", 
                Description = "Preferred rates for high-volume partners",
                DefaultMarkupPercentage = 10m, 
                IsActive = true, 
                SortOrder = 2 
            },
            new PricingTier 
            { 
                Name = "Corporate", 
                Description = "Corporate travel accounts with negotiated rates",
                DefaultMarkupPercentage = 12m, 
                IsActive = true, 
                SortOrder = 3 
            },
            new PricingTier 
            { 
                Name = "Direct Consumer", 
                Description = "Individual travelers booking directly",
                DefaultMarkupPercentage = 25m, 
                IsActive = true, 
                SortOrder = 4 
            },
            new PricingTier 
            { 
                Name = "Wholesale", 
                Description = "Bulk booking partners and wholesalers",
                DefaultMarkupPercentage = 8m, 
                IsActive = true, 
                SortOrder = 5 
            }
        };

        foreach (var tier in tiers)
        {
            var exists = await _db.PricingTiers.AnyAsync(x => x.Name == tier.Name);
            if (!exists)
            {
                _db.PricingTiers.Add(tier);
            }
        }

        await _db.SaveChangesAsync();
    }

    private async Task SeedDestinationsAsync()
    {
        // Keep this additive and idempotent.
        var destinations = new[]
        {
            new Destination { Name = "Makkah", CountryCode = "SA", CountryName = "Saudi Arabia", Region = "Middle East", SortOrder = 1 },
            new Destination { Name = "Madinah", CountryCode = "SA", CountryName = "Saudi Arabia", Region = "Middle East", SortOrder = 2 },
            new Destination { Name = "Jeddah", CountryCode = "SA", CountryName = "Saudi Arabia", Region = "Middle East", SortOrder = 3 },
            new Destination { Name = "Riyadh", CountryCode = "SA", CountryName = "Saudi Arabia", Region = "Middle East", SortOrder = 4 },
            new Destination { Name = "Taif", CountryCode = "SA", CountryName = "Saudi Arabia", Region = "Middle East", SortOrder = 5 },

            new Destination { Name = "Dubai", CountryCode = "AE", CountryName = "UAE", Region = "Middle East", SortOrder = 10 },
            new Destination { Name = "Abu Dhabi", CountryCode = "AE", CountryName = "UAE", Region = "Middle East", SortOrder = 11 },
            new Destination { Name = "Sharjah", CountryCode = "AE", CountryName = "UAE", Region = "Middle East", SortOrder = 12 },

            new Destination { Name = "Cairo", CountryCode = "EG", CountryName = "Egypt", Region = "Africa", SortOrder = 20 },
            new Destination { Name = "Alexandria", CountryCode = "EG", CountryName = "Egypt", Region = "Africa", SortOrder = 21 },

            new Destination { Name = "Cape Town", CountryCode = "ZA", CountryName = "South Africa", Region = "Africa", SortOrder = 30 },
            new Destination { Name = "Johannesburg", CountryCode = "ZA", CountryName = "South Africa", Region = "Africa", SortOrder = 31 },
            new Destination { Name = "Durban", CountryCode = "ZA", CountryName = "South Africa", Region = "Africa", SortOrder = 32 },

            new Destination { Name = "Istanbul", CountryCode = "TR", CountryName = "Turkey", Region = "Europe", SortOrder = 40 },
            new Destination { Name = "London", CountryCode = "GB", CountryName = "United Kingdom", Region = "Europe", SortOrder = 41 },
            new Destination { Name = "Paris", CountryCode = "FR", CountryName = "France", Region = "Europe", SortOrder = 42 }
        };

        foreach (var d in destinations)
        {
            var exists = await _db.Destinations.AnyAsync(x => x.Name == d.Name && x.CountryCode == d.CountryCode);
            if (!exists)
            {
                _db.Destinations.Add(d);
            }
        }

        await _db.SaveChangesAsync();
    }

    private async Task SeedSuppliersAsync()
    {
        // Keep this additive and idempotent.
        var seed = new[]
        {
            new Supplier { Name = "Al Haram Hotels", ContactName = "Ahmed", ContactEmail = "bookings@alharamhotels.com", ContactPhone = "+966-555-1234" },
            new Supplier { Name = "Saudi Airlines GSA", ContactName = "Mohammed", ContactEmail = "groups@saudiagsa.co.za", ContactPhone = "+27-11-555-0001" },
            new Supplier { Name = "Hajj Tours Transport", ContactName = "Yusuf", ContactEmail = "transport@hajjtours.com", ContactPhone = "+966-555-5678" },
            new Supplier { Name = "Ziyarah Excursions", ContactName = "Fatima", ContactEmail = "tours@ziyarah.com", ContactPhone = "+966-555-9012" },
            new Supplier { Name = "Saudi Visa Services", ContactName = "Omar", ContactEmail = "visas@saudivisa.co.za", ContactPhone = "+27-11-555-0002" }
        };

        foreach (var s in seed)
        {
            var exists = await _db.Suppliers.AnyAsync(x => x.Name == s.Name);
            if (!exists)
            {
                _db.Suppliers.Add(s);
            }
        }

        // Add a bunch more suppliers (dev-only) if the table is small.
        var supplierCount = await _db.Suppliers.CountAsync();
        if (supplierCount < 25)
        {
            var random = new Random(1337);
            var suffixes = new[] { "Travel", "Hospitality", "Group Services", "DMC", "Logistics", "Tours", "Transfers", "Air", "Visa", "Hotels" };
            var cities = new[] { "Makkah", "Madinah", "Jeddah", "Riyadh", "Dubai", "Abu Dhabi", "Cairo", "Cape Town", "Johannesburg", "Istanbul" };
            var contacts = new[] { "Aisha", "Bilal", "Hassan", "Layla", "Mariam", "Omar", "Yusuf", "Zain", "Noor", "Sami" };

            for (var i = supplierCount; i < 30; i++)
            {
                var city = cities[random.Next(cities.Length)];
                var suffix = suffixes[random.Next(suffixes.Length)];
                var name = $"{city} {suffix} {i + 1}";

                if (await _db.Suppliers.AnyAsync(x => x.Name == name))
                {
                    continue;
                }

                var contact = contacts[random.Next(contacts.Length)];
                _db.Suppliers.Add(new Supplier
                {
                    Name = name,
                    ContactName = contact,
                    ContactEmail = $"{contact.ToLowerInvariant()}.{(i + 1)}@{city.Replace(" ", "").ToLowerInvariant()}.example",
                    ContactPhone = $"+966-55-{random.Next(1000000, 9999999)}"
                });
            }
        }

        await _db.SaveChangesAsync();
    }

    private async Task SeedInventoryItemsAsync()
    {
        // If we already have a decent amount, don't bloat dev DB on every run.
        var existingCount = await _db.InventoryItems.CountAsync();
        if (existingCount >= 80)
        {
            _logger.LogInformation("Inventory already has {Count} items, skipping inventory seed", existingCount);
            return;
        }

        // Get references to seeded data
        var destinations = await _db.Destinations.AsNoTracking().OrderBy(d => d.SortOrder).ToListAsync();
        var suppliers = await _db.Suppliers.AsNoTracking().OrderBy(s => s.Id).ToListAsync();

        if (destinations.Count == 0 || suppliers.Count == 0)
        {
            _logger.LogWarning("Cannot seed inventory: destinations or suppliers missing");
            return;
        }

        var random = new Random(20251219);
        var hotelSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Al Haram Hotels");
        var flightSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Saudi Airlines GSA");
        var transferSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Hajj Tours Transport");
        var excursionSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Ziyarah Excursions");
        var visaSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Saudi Visa Services");

        var items = new List<InventoryItem>
        {
            // A few named “anchor” items
            new() { Name = "Pullman ZamZam Makkah", Type = InventoryType.Hotel, Description = "5-star hotel overlooking the Haram", Rating = 5, DestinationId = destinations.First(d => d.Name == "Makkah").Id, SupplierId = hotelSupplier.Id, BaseCost = 5000m },
            new() { Name = "Swissotel Al Maqam", Type = InventoryType.Hotel, Description = "5-star hotel in Abraj Al-Bait", Rating = 5, DestinationId = destinations.First(d => d.Name == "Makkah").Id, SupplierId = hotelSupplier.Id, BaseCost = 4500m },
            new() { Name = "Hilton Makkah Convention", Type = InventoryType.Hotel, Description = "4-star hotel near Haram", Rating = 4, DestinationId = destinations.First(d => d.Name == "Makkah").Id, SupplierId = hotelSupplier.Id, BaseCost = 3000m },
            new() { Name = "Oberoi Madinah", Type = InventoryType.Hotel, Description = "5-star hotel near Masjid Nabawi", Rating = 5, DestinationId = destinations.First(d => d.Name == "Madinah").Id, SupplierId = hotelSupplier.Id, BaseCost = 4000m },
            new() { Name = "Dar Al Taqwa Madinah", Type = InventoryType.Hotel, Description = "4-star hotel walking distance to Haram", Rating = 4, DestinationId = destinations.First(d => d.Name == "Madinah").Id, SupplierId = hotelSupplier.Id, BaseCost = 2500m },

            new() { Name = "JNB-JED Saudia Direct", Type = InventoryType.Flight, Description = "Direct flight Johannesburg to Jeddah", DestinationId = destinations.First(d => d.Name == "Jeddah").Id, SupplierId = flightSupplier.Id, BaseCost = 12000m },
            new() { Name = "CPT-JED via DXB", Type = InventoryType.Flight, Description = "Cape Town to Jeddah via Dubai", DestinationId = destinations.First(d => d.Name == "Jeddah").Id, SupplierId = flightSupplier.Id, BaseCost = 15000m },

            new() { Name = "Ziyarah Makkah Full Day", Type = InventoryType.Excursion, Description = "Full day ziyarah tour", DestinationId = destinations.First(d => d.Name == "Makkah").Id, SupplierId = excursionSupplier.Id, BaseCost = 350m },
            new() { Name = "Ziyarah Madinah Half Day", Type = InventoryType.Excursion, Description = "Half day ziyarah tour", DestinationId = destinations.First(d => d.Name == "Madinah").Id, SupplierId = excursionSupplier.Id, BaseCost = 250m },

            new() { Name = "JED Airport to Makkah (Private)", Type = InventoryType.Transfer, Description = "Private transfer JED → Makkah", DestinationId = destinations.First(d => d.Name == "Makkah").Id, SupplierId = transferSupplier.Id, BaseCost = 400m },
            new() { Name = "Makkah to Madinah (Coach)", Type = InventoryType.Transfer, Description = "Inter-city transfer Makkah → Madinah", DestinationId = destinations.First(d => d.Name == "Madinah").Id, SupplierId = transferSupplier.Id, BaseCost = 600m },

            new() { Name = "Saudi Umrah Visa", Type = InventoryType.Visa, Description = "Umrah visa processing", DestinationId = destinations.First(d => d.Name == "Makkah").Id, SupplierId = visaSupplier.Id, BaseCost = 850m }
        };

        // Generate additional inventory
        var hotelPrefixes = new[] { "Grand", "Royal", "Al", "Movenpick", "Hilton", "Marriott", "Swissotel", "Pullman" };
        var hotelSuffixes = new[] { "Residences", "Hotel", "Suites", "Plaza", "Tower", "Palace" };

        void AddIfMissing(InventoryItem item)
        {
            if (_db.InventoryItems.Any(x => x.Name == item.Name))
            {
                return;
            }
            items.Add(item);
        }

        // Hotels
        for (var i = 0; i < 50; i++)
        {
            var dest = destinations[random.Next(destinations.Count)];
            var prefix = hotelPrefixes[random.Next(hotelPrefixes.Length)];
            var suffix = hotelSuffixes[random.Next(hotelSuffixes.Length)];
            var rating = random.Next(3, 6);
            var name = $"{prefix} {dest.Name} {suffix}";

            AddIfMissing(new InventoryItem
            {
                Name = name,
                Type = InventoryType.Hotel,
                Description = $"{rating}-star hotel in {dest.Name}",
                Rating = rating,
                DestinationId = dest.Id,
                SupplierId = hotelSupplier.Id,
                BaseCost = 1200m + (rating * 600m) + random.Next(0, 900)
            });
        }

        // Transfers
        for (var i = 0; i < 15; i++)
        {
            var dest = destinations[random.Next(destinations.Count)];
            var name = $"{dest.Name} Transfers {i + 1}";
            AddIfMissing(new InventoryItem
            {
                Name = name,
                Type = InventoryType.Transfer,
                Description = $"Private and shared transfers in {dest.Name}",
                DestinationId = dest.Id,
                SupplierId = transferSupplier.Id,
                BaseCost = 200m + random.Next(0, 700)
            });
        }

        // Excursions
        for (var i = 0; i < 15; i++)
        {
            var dest = destinations[random.Next(destinations.Count)];
            var name = $"{dest.Name} City Tour {i + 1}";
            AddIfMissing(new InventoryItem
            {
                Name = name,
                Type = InventoryType.Excursion,
                Description = $"Guided excursion in {dest.Name}",
                DestinationId = dest.Id,
                SupplierId = excursionSupplier.Id,
                BaseCost = 150m + random.Next(0, 950)
            });
        }

        // Flights
        for (var i = 0; i < 20; i++)
        {
            var dest = destinations[random.Next(destinations.Count)];
            var name = $"DEV Flight to {dest.Name} {i + 1}";
            AddIfMissing(new InventoryItem
            {
                Name = name,
                Type = InventoryType.Flight,
                Description = $"Sample flight product to {dest.Name}",
                DestinationId = dest.Id,
                SupplierId = flightSupplier.Id,
                BaseCost = 6000m + random.Next(0, 14000)
            });
        }

        // Visas
        for (var i = 0; i < 10; i++)
        {
            var dest = destinations[random.Next(destinations.Count)];
            var name = $"{dest.CountryCode} Visa Service {i + 1}";
            AddIfMissing(new InventoryItem
            {
                Name = name,
                Type = InventoryType.Visa,
                Description = $"Visa processing service for {dest.CountryName}",
                DestinationId = dest.Id,
                SupplierId = visaSupplier.Id,
                BaseCost = 250m + random.Next(0, 900)
            });
        }

        await _db.InventoryItems.AddRangeAsync(items);
        await _db.SaveChangesAsync();
    }

    private async Task SeedRateCardsAsync()
    {
        var existingCount = await _db.RateCards.CountAsync();
        if (existingCount >= 60)
        {
            _logger.LogInformation("Rate cards already has {Count} items, skipping rate card seed", existingCount);
            return;
        }

        var random = new Random(20251219);
        var roomTypes = await _db.RoomTypes.AsNoTracking().Where(r => r.IsActive).OrderBy(r => r.SortOrder).ToListAsync();
        var mealPlans = await _db.MealPlans.AsNoTracking().Where(m => m.IsActive).OrderBy(m => m.SortOrder).ToListAsync();
        var categories = await _db.RateCategories.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.SortOrder).ToListAsync();

        if (roomTypes.Count == 0 || mealPlans.Count == 0)
        {
            _logger.LogWarning("Cannot seed rate cards: room types/meal plans missing");
            return;
        }

        var inventory = await _db.InventoryItems
            .Include(i => i.Destination)
            .OrderBy(i => i.Id)
            .ToListAsync();

        var currencies = new[] { "ZAR", "USD", "SAR", "AED", "EUR" };
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var validFrom = today.AddMonths(-1);
        var validTo = today.AddMonths(12);

        var toCreate = new List<RateCard>();

        foreach (var item in inventory)
        {
            // Create rate cards for most inventory items, but cap total.
            if (toCreate.Count + existingCount >= 80)
            {
                break;
            }

            var alreadyHas = await _db.RateCards.AnyAsync(rc => rc.InventoryItemId == item.Id);
            if (alreadyHas)
            {
                continue;
            }

            var contractCurrency = item.Destination?.CountryCode switch
            {
                "SA" => "SAR",
                "AE" => "AED",
                "ZA" => "ZAR",
                _ => currencies[random.Next(currencies.Length)]
            };

            var defaultMealPlan = item.Type == InventoryType.Hotel ? mealPlans[random.Next(mealPlans.Count)] : null;

            var rc = new RateCard
            {
                Name = $"{item.Name} {DateTime.UtcNow.Year}",
                InventoryItemId = item.Id,
                ContractCurrency = contractCurrency,
                DefaultMealPlanId = defaultMealPlan?.Id,
                ValidFrom = validFrom,
                ValidTo = validTo,
                Status = random.NextDouble() < 0.75 ? RateCardStatus.Active : RateCardStatus.Draft,
                Notes = "DEV seeded rate card"
            };

            // Two simple seasons
            var s1 = new RateSeason
            {
                Name = "Low Season",
                StartDate = validFrom,
                EndDate = validFrom.AddMonths(5),
                SortOrder = 1,
                IsBlackout = false,
                Notes = "DEV"
            };

            var s2 = new RateSeason
            {
                Name = "High Season",
                StartDate = validFrom.AddMonths(6),
                EndDate = validTo,
                SortOrder = 2,
                IsBlackout = false,
                Notes = "DEV"
            };

            void AddRates(RateSeason season, decimal multiplier)
            {
                if (item.Type == InventoryType.Hotel)
                {
                    var pickedRoomTypes = roomTypes.Take(3).ToList();
                    foreach (var rt in pickedRoomTypes)
                    {
                        var baseRate = Math.Max(250m, item.BaseCost) * multiplier;
                        var weekday = baseRate + (rt.SortOrder * 75m) + random.Next(0, 250);
                        season.Rates.Add(new RoomRate
                        {
                            RoomTypeId = rt.Id,
                            MealPlanId = defaultMealPlan?.Id,
                            WeekdayRate = decimal.Round(weekday, 2),
                            WeekendRate = decimal.Round(weekday * 1.08m, 2),
                            IsIncluded = true
                        });
                    }
                }
                else
                {
                    var relevant = categories.Where(c => c.ForType == item.Type).OrderBy(c => c.SortOrder).Take(3).ToList();
                    if (relevant.Count == 0)
                    {
                        relevant = categories.Take(2).ToList();
                    }

                    foreach (var cat in relevant)
                    {
                        // RoomTypeId is required in schema; use Single Room as a harmless default for non-hotels.
                        var baseRate = Math.Max(50m, item.BaseCost) * multiplier;
                        var weekday = baseRate + (cat.SortOrder * 50m) + random.Next(0, 150);
                        season.Rates.Add(new RoomRate
                        {
                            RoomTypeId = roomTypes[0].Id,
                            RateCategoryId = cat.Id,
                            WeekdayRate = decimal.Round(weekday, 2),
                            WeekendRate = null,
                            IsIncluded = true
                        });
                    }
                }
            }

            AddRates(s1, multiplier: 0.90m);
            AddRates(s2, multiplier: 1.15m);

            rc.Seasons.Add(s1);
            rc.Seasons.Add(s2);

            toCreate.Add(rc);
        }

        if (toCreate.Count > 0)
        {
            await _db.RateCards.AddRangeAsync(toCreate);
            await _db.SaveChangesAsync();
        }
    }

    private async Task SeedClientsAndQuotesAsync()
    {
        // Clients
        var clientCount = await _db.Clients.CountAsync();
        if (clientCount < 30)
        {
            var random = new Random(20251219);
            var firstNames = new[] { "Amina", "Zahra", "Omar", "Yusuf", "Fatima", "Hassan", "Layla", "Bilal", "Noor", "Sami", "Zainab", "Khalid" };
            var lastNames = new[] { "Khan", "Ahmed", "Patel", "Ali", "Hussain", "Mohamed", "Ismail", "Rahman", "Abdullah", "Suleman", "Naidoo", "Meyer" };
            var companies = new[] { "Blue Horizon Travel", "Crescent Tours", "Atlas Umrah", "Sunrise Holidays", "Nile Ventures", "Cape Pilgrims", "Desert Gate" };

            for (var i = clientCount; i < 40; i++)
            {
                var fn = firstNames[random.Next(firstNames.Length)];
                var ln = lastNames[random.Next(lastNames.Length)];
                var name = $"{fn} {ln}";
                var email = $"{fn.ToLowerInvariant()}.{ln.ToLowerInvariant()}.{i + 1}@example.dev";

                if (await _db.Clients.AnyAsync(c => c.Email == email))
                {
                    continue;
                }

                _db.Clients.Add(new Client
                {
                    Name = name,
                    Company = companies[random.Next(companies.Length)],
                    Email = email,
                    Phone = $"+27-10-{random.Next(1000000, 9999999)}",
                    Country = random.NextDouble() < 0.5 ? "South Africa" : "Saudi Arabia",
                    Notes = "DEV seeded client"
                });
            }

            await _db.SaveChangesAsync();
        }

        // Quotes
        var quoteCount = await _db.Quotes.CountAsync();
        if (quoteCount >= 60)
        {
            _logger.LogInformation("Quotes already has {Count} items, skipping quote seed", quoteCount);
            return;
        }

        var randomQuotes = new Random(20251219);
        var clients = await _db.Clients.AsNoTracking().OrderBy(c => c.Id).ToListAsync();
        var rateCards = await _db.RateCards.AsNoTracking().OrderBy(rc => rc.Id).ToListAsync();

        if (clients.Count == 0 || rateCards.Count == 0)
        {
            _logger.LogWarning("Cannot seed quotes: clients or rate cards missing");
            return;
        }

        string GenerateReference(int index) => $"QT-DEV-{index:00000}";

        var nextIndex = quoteCount + 1;
        var outputCurrencies = new[] { "ZAR", "USD", "SAR", "AED", "EUR" };

        for (var i = quoteCount; i < 80; i++)
        {
            // Ensure unique reference number
            var reference = GenerateReference(nextIndex++);
            while (await _db.Quotes.AnyAsync(q => q.ReferenceNumber == reference))
            {
                reference = GenerateReference(nextIndex++);
            }

            var client = clients[randomQuotes.Next(clients.Count)];

            var quote = new Quote
            {
                ReferenceNumber = reference,
                Status = (QuoteStatus)randomQuotes.Next(0, 4),
                ClientId = client.Id,
                ClientName = client.Name,
                ClientEmail = client.Email,
                ClientPhone = client.Phone,
                OutputCurrency = outputCurrencies[randomQuotes.Next(outputCurrencies.Length)],
                MarkupPercentage = 5m + (decimal)randomQuotes.Next(0, 16),
                Notes = randomQuotes.NextDouble() < 0.25 ? "DEV seeded quote" : null,
                ValidUntil = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7 + randomQuotes.Next(0, 30)))
            };

            var rcCount = 1 + randomQuotes.Next(0, 3);
            var used = new HashSet<int>();
            for (var j = 0; j < rcCount; j++)
            {
                var rc = rateCards[randomQuotes.Next(rateCards.Count)];
                if (!used.Add(rc.Id))
                {
                    continue;
                }

                quote.QuoteRateCards.Add(new QuoteRateCard
                {
                    RateCardId = rc.Id,
                    SortOrder = j + 1
                });
            }

            _db.Quotes.Add(quote);
        }

        await _db.SaveChangesAsync();
    }

    private async Task UpsertSystemSettingAsync(string key, string value)
    {
        var existing = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Key == key);
        if (existing == null)
        {
            _db.SystemSettings.Add(new SystemSetting { Key = key, Value = value });
            return;
        }

        existing.Value = value;
    }
}
