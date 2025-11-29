using AgencyCardPro.Data;
using AgencyCardPro.Data.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Services;

/// <summary>
/// Seeds demo data for development/testing purposes.
/// Controlled by appsettings "SeedDemoData" flag.
/// </summary>
public class DemoDataSeeder
{
    private readonly AppDbContext _db;
    private readonly ILogger<DemoDataSeeder> _logger;

    public DemoDataSeeder(AppDbContext db, ILogger<DemoDataSeeder> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        // Check if demo data already exists (use a known demo destination)
        if (await _db.Destinations.AnyAsync(d => d.Name == "Makkah" && d.CountryCode == "SA"))
        {
            _logger.LogInformation("Demo data already exists, skipping seed");
            return;
        }

        _logger.LogInformation("Seeding demo data...");

        await SeedDestinationsAsync();
        await SeedSuppliersAsync();
        await SeedInventoryItemsAsync();

        await _db.SaveChangesAsync();
        _logger.LogInformation("Demo data seeded successfully");
    }

    private async Task SeedDestinationsAsync()
    {
        var destinations = new[]
        {
            new Destination { Name = "Makkah", CountryCode = "SA", CountryName = "Saudi Arabia", Region = "Middle East", SortOrder = 1 },
            new Destination { Name = "Madinah", CountryCode = "SA", CountryName = "Saudi Arabia", Region = "Middle East", SortOrder = 2 },
            new Destination { Name = "Jeddah", CountryCode = "SA", CountryName = "Saudi Arabia", Region = "Middle East", SortOrder = 3 },
            new Destination { Name = "Dubai", CountryCode = "AE", CountryName = "UAE", Region = "Middle East", SortOrder = 10 },
            new Destination { Name = "Cairo", CountryCode = "EG", CountryName = "Egypt", Region = "Africa", SortOrder = 20 }
        };

        await _db.Destinations.AddRangeAsync(destinations);
        await _db.SaveChangesAsync();
    }

    private async Task SeedSuppliersAsync()
    {
        var suppliers = new[]
        {
            new Supplier { Name = "Al Haram Hotels", ContactName = "Ahmed", ContactEmail = "bookings@alharamhotels.com", ContactPhone = "+966-555-1234" },
            new Supplier { Name = "Saudi Airlines GSA", ContactName = "Mohammed", ContactEmail = "groups@saudiagsa.co.za", ContactPhone = "+27-11-555-0001" },
            new Supplier { Name = "Hajj Tours Transport", ContactName = "Yusuf", ContactEmail = "transport@hajjtours.com", ContactPhone = "+966-555-5678" },
            new Supplier { Name = "Ziyarah Excursions", ContactName = "Fatima", ContactEmail = "tours@ziyarah.com", ContactPhone = "+966-555-9012" },
            new Supplier { Name = "Saudi Visa Services", ContactName = "Omar", ContactEmail = "visas@saudivisa.co.za", ContactPhone = "+27-11-555-0002" }
        };

        await _db.Suppliers.AddRangeAsync(suppliers);
        await _db.SaveChangesAsync();
    }

    private async Task SeedInventoryItemsAsync()
    {
        // Get references to seeded data
        var makkah = await _db.Destinations.FirstAsync(d => d.Name == "Makkah");
        var madinah = await _db.Destinations.FirstAsync(d => d.Name == "Madinah");
        var jeddah = await _db.Destinations.FirstAsync(d => d.Name == "Jeddah");
        var dubai = await _db.Destinations.FirstAsync(d => d.Name == "Dubai");

        var hotelSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Al Haram Hotels");
        var flightSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Saudi Airlines GSA");
        var transferSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Hajj Tours Transport");
        var excursionSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Ziyarah Excursions");
        var visaSupplier = await _db.Suppliers.FirstAsync(s => s.Name == "Saudi Visa Services");

        var items = new List<InventoryItem>
        {
            // Hotels
            new() { Name = "Pullman ZamZam Makkah", Type = InventoryType.Hotel, Description = "5-star hotel overlooking the Haram", Rating = 5, DestinationId = makkah.Id, SupplierId = hotelSupplier.Id, BaseCost = 5000m },
            new() { Name = "Swissotel Al Maqam", Type = InventoryType.Hotel, Description = "5-star hotel in Abraj Al-Bait", Rating = 5, DestinationId = makkah.Id, SupplierId = hotelSupplier.Id, BaseCost = 4500m },
            new() { Name = "Hilton Makkah Convention", Type = InventoryType.Hotel, Description = "4-star hotel near Haram", Rating = 4, DestinationId = makkah.Id, SupplierId = hotelSupplier.Id, BaseCost = 3000m },
            new() { Name = "Oberoi Madinah", Type = InventoryType.Hotel, Description = "5-star hotel near Masjid Nabawi", Rating = 5, DestinationId = madinah.Id, SupplierId = hotelSupplier.Id, BaseCost = 4000m },
            new() { Name = "Dar Al Taqwa Madinah", Type = InventoryType.Hotel, Description = "4-star hotel walking distance to Haram", Rating = 4, DestinationId = madinah.Id, SupplierId = hotelSupplier.Id, BaseCost = 2500m },

            // Flights
            new() { Name = "JNB-JED Saudia Direct", Type = InventoryType.Flight, Description = "Direct flight Johannesburg to Jeddah on Saudi Airlines", DestinationId = jeddah.Id, SupplierId = flightSupplier.Id, BaseCost = 12000m },
            new() { Name = "CPT-JED Emirates via DXB", Type = InventoryType.Flight, Description = "Cape Town to Jeddah via Dubai on Emirates", DestinationId = jeddah.Id, SupplierId = flightSupplier.Id, BaseCost = 15000m },
            new() { Name = "DUR-JED Saudia via JNB", Type = InventoryType.Flight, Description = "Durban to Jeddah via Johannesburg on Saudi Airlines", DestinationId = jeddah.Id, SupplierId = flightSupplier.Id, BaseCost = 13000m },

            // Excursions
            new() { Name = "Ziyarah Makkah Full Day", Type = InventoryType.Excursion, Description = "Visit to Jabal Nur, Jabal Thawr, Hudaibiyah, Mina, Arafat, Muzdalifah", DestinationId = makkah.Id, SupplierId = excursionSupplier.Id, BaseCost = 350m },
            new() { Name = "Ziyarah Madinah Half Day", Type = InventoryType.Excursion, Description = "Visit to Quba, Uhud, Qiblatain, Seven Mosques", DestinationId = madinah.Id, SupplierId = excursionSupplier.Id, BaseCost = 250m },
            new() { Name = "Dubai City Tour", Type = InventoryType.Excursion, Description = "Full day Dubai sightseeing including Burj Khalifa", DestinationId = dubai.Id, SupplierId = excursionSupplier.Id, BaseCost = 800m },

            // Transfers
            new() { Name = "JED Airport to Makkah", Type = InventoryType.Transfer, Description = "Private transfer from King Abdulaziz International Airport to Makkah hotels", DestinationId = makkah.Id, SupplierId = transferSupplier.Id, BaseCost = 400m },
            new() { Name = "Makkah to Madinah", Type = InventoryType.Transfer, Description = "Inter-city transfer between Makkah and Madinah", DestinationId = madinah.Id, SupplierId = transferSupplier.Id, BaseCost = 600m },
            new() { Name = "Madinah to JED Airport", Type = InventoryType.Transfer, Description = "Private transfer from Madinah hotels to Jeddah Airport", DestinationId = jeddah.Id, SupplierId = transferSupplier.Id, BaseCost = 500m },
            new() { Name = "Dubai Airport Transfers", Type = InventoryType.Transfer, Description = "DXB Airport to Dubai hotel roundtrip", DestinationId = dubai.Id, SupplierId = transferSupplier.Id, BaseCost = 300m },

            // Visas
            new() { Name = "Saudi Umrah Visa", Type = InventoryType.Visa, Description = "Umrah visa processing for South African passport holders", DestinationId = makkah.Id, SupplierId = visaSupplier.Id, BaseCost = 850m },
            new() { Name = "Saudi Tourist Visa", Type = InventoryType.Visa, Description = "Tourist e-visa for Saudi Arabia", DestinationId = makkah.Id, SupplierId = visaSupplier.Id, BaseCost = 750m },
            new() { Name = "UAE Tourist Visa", Type = InventoryType.Visa, Description = "UAE tourist visa for stopover", DestinationId = dubai.Id, SupplierId = visaSupplier.Id, BaseCost = 450m }
        };

        await _db.InventoryItems.AddRangeAsync(items);
    }
}
