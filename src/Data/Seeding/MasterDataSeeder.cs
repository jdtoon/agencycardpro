using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.Settings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Data.Seeding;

/// <summary>
/// Seeds master data required for the application to function.
/// </summary>
public static class MasterDataSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedRoomTypes(modelBuilder);
        SeedMealPlans(modelBuilder);
        SeedCurrencies(modelBuilder);
        SeedRateCategories(modelBuilder);
        SeedAgencySettings(modelBuilder);
    }

    private static void SeedRoomTypes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoomType>().HasData(
            new RoomType { Id = 1, Code = "SGL", Name = "Single Room", SortOrder = 1 },
            new RoomType { Id = 2, Code = "DBL", Name = "Double Room", SortOrder = 2 },
            new RoomType { Id = 3, Code = "TWN", Name = "Twin Room", SortOrder = 3 },
            new RoomType { Id = 4, Code = "TRP", Name = "Triple Room", SortOrder = 4 },
            new RoomType { Id = 5, Code = "QAD", Name = "Quad Room", SortOrder = 5 },
            new RoomType { Id = 6, Code = "STE", Name = "Suite", SortOrder = 6 },
            new RoomType { Id = 7, Code = "FAM", Name = "Family Room", SortOrder = 7 }
        );
    }

    private static void SeedMealPlans(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MealPlan>().HasData(
            new MealPlan { Id = 1, Code = "RO", Name = "Room Only", Description = "No meals included", SortOrder = 1 },
            new MealPlan { Id = 2, Code = "BB", Name = "Bed & Breakfast", Description = "Breakfast included", SortOrder = 2 },
            new MealPlan { Id = 3, Code = "HB", Name = "Half Board", Description = "Breakfast and dinner included", SortOrder = 3 },
            new MealPlan { Id = 4, Code = "FB", Name = "Full Board", Description = "All meals included", SortOrder = 4 },
            new MealPlan { Id = 5, Code = "AI", Name = "All Inclusive", Description = "All meals, snacks, and beverages included", SortOrder = 5 }
        );
    }

    private static void SeedCurrencies(ModelBuilder modelBuilder)
    {
        // Rates relative to ZAR as base currency
        modelBuilder.Entity<Currency>().HasData(
            new Currency { Id = 1, Code = "ZAR", Name = "South African Rand", Symbol = "R", ExchangeRate = 1m, IsBaseCurrency = true },
            new Currency { Id = 2, Code = "USD", Name = "US Dollar", Symbol = "$", ExchangeRate = 0.055m },
            new Currency { Id = 3, Code = "EUR", Name = "Euro", Symbol = "€", ExchangeRate = 0.051m },
            new Currency { Id = 4, Code = "GBP", Name = "British Pound", Symbol = "£", ExchangeRate = 0.044m },
            new Currency { Id = 5, Code = "SAR", Name = "Saudi Riyal", Symbol = "﷼", ExchangeRate = 0.21m },
            new Currency { Id = 6, Code = "AED", Name = "UAE Dirham", Symbol = "د.إ", ExchangeRate = 0.20m },
            new Currency { Id = 7, Code = "INR", Name = "Indian Rupee", Symbol = "₹", ExchangeRate = 4.6m },
            new Currency { Id = 8, Code = "PKR", Name = "Pakistani Rupee", Symbol = "₨", ExchangeRate = 15.3m },
            new Currency { Id = 9, Code = "EGP", Name = "Egyptian Pound", Symbol = "E£", ExchangeRate = 1.7m }
        );
    }

    private static void SeedRateCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RateCategory>().HasData(
            // Flight Classes
            new RateCategory { Id = 1, ForType = InventoryType.Flight, Code = "ECO", Name = "Economy Class", SortOrder = 1 },
            new RateCategory { Id = 2, ForType = InventoryType.Flight, Code = "PRM", Name = "Premium Economy", SortOrder = 2 },
            new RateCategory { Id = 3, ForType = InventoryType.Flight, Code = "BUS", Name = "Business Class", SortOrder = 3 },
            new RateCategory { Id = 4, ForType = InventoryType.Flight, Code = "FST", Name = "First Class", SortOrder = 4 },

            // Excursion Ticket Types
            new RateCategory { Id = 5, ForType = InventoryType.Excursion, Code = "ADT", Name = "Adult", Description = "12+ years", SortOrder = 1 },
            new RateCategory { Id = 6, ForType = InventoryType.Excursion, Code = "CHD", Name = "Child", Description = "2-11 years", SortOrder = 2 },
            new RateCategory { Id = 7, ForType = InventoryType.Excursion, Code = "INF", Name = "Infant", Description = "0-2 years", SortOrder = 3 },
            new RateCategory { Id = 8, ForType = InventoryType.Excursion, Code = "SNR", Name = "Senior", Description = "60+ years", SortOrder = 4 },
            new RateCategory { Id = 9, ForType = InventoryType.Excursion, Code = "PVT", Name = "Private Tour", Description = "Exclusive private tour", SortOrder = 5 },

            // Transfer Vehicle Types
            new RateCategory { Id = 10, ForType = InventoryType.Transfer, Code = "SDN", Name = "Sedan", Description = "Standard sedan car", Capacity = 3, SortOrder = 1 },
            new RateCategory { Id = 11, ForType = InventoryType.Transfer, Code = "SUV", Name = "SUV", Description = "Sport utility vehicle", Capacity = 5, SortOrder = 2 },
            new RateCategory { Id = 12, ForType = InventoryType.Transfer, Code = "VAN", Name = "Van", Description = "Passenger van", Capacity = 7, SortOrder = 3 },
            new RateCategory { Id = 13, ForType = InventoryType.Transfer, Code = "MNB", Name = "Minibus", Description = "Mini coach", Capacity = 14, SortOrder = 4 },
            new RateCategory { Id = 14, ForType = InventoryType.Transfer, Code = "BUS", Name = "Coach", Description = "Full-size coach bus", Capacity = 45, SortOrder = 5 },
            new RateCategory { Id = 15, ForType = InventoryType.Transfer, Code = "LUX", Name = "Luxury", Description = "Premium luxury vehicle", Capacity = 3, SortOrder = 6 },

            // Visa Processing Types
            new RateCategory { Id = 16, ForType = InventoryType.Visa, Code = "STD", Name = "Standard", Description = "Normal processing (5-7 days)", SortOrder = 1 },
            new RateCategory { Id = 17, ForType = InventoryType.Visa, Code = "EXP", Name = "Express", Description = "Fast processing (2-3 days)", SortOrder = 2 },
            new RateCategory { Id = 18, ForType = InventoryType.Visa, Code = "URG", Name = "Urgent", Description = "Rush processing (24-48 hours)", SortOrder = 3 },
            new RateCategory { Id = 19, ForType = InventoryType.Visa, Code = "VIP", Name = "VIP Service", Description = "Premium concierge service", SortOrder = 4 }
        );
    }

    private static void SeedAgencySettings(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AgencySettings>().HasData(
            new AgencySettings
            {
                Id = 1,
                AgencyName = "Travel Agency",
                PrimaryColor = "#10B981",
                SecondaryColor = "#064E3B",
                PdfFooterText = "Terms & Conditions Apply. Rates are subject to availability.",
                CreatedAt = new DateTime(2025, 11, 28, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 11, 28, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
