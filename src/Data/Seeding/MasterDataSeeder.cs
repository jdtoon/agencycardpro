using AgencyCardPro.Modules.Branding.Entities;
using AgencyCardPro.Modules.Inventory.Entities;
using AgencyCardPro.Modules.RateCards.Entities;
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
        SeedRateCardTemplates(modelBuilder);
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

    private static void SeedRateCardTemplates(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RateCardTemplate>().HasData(
            // Hotel Templates
            new RateCardTemplate
            {
                Id = 1,
                Name = "4-Season Standard",
                ForType = InventoryType.Hotel,
                Description = "Peak, High, Shoulder, and Low seasons - typical for most hotels",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Peak Season","monthStart":12,"dayStart":15,"monthEnd":1,"dayEnd":10,"sortOrder":1,"notes":"Christmas/New Year period"},
                    {"name":"High Season","monthStart":6,"dayStart":15,"monthEnd":8,"dayEnd":31,"sortOrder":2,"notes":"Winter peak (Southern Hemisphere)"},
                    {"name":"Shoulder Season","monthStart":9,"dayStart":1,"monthEnd":11,"dayEnd":30,"sortOrder":3,"notes":"Moderate demand period"},
                    {"name":"Low Season","monthStart":2,"dayStart":1,"monthEnd":5,"dayEnd":31,"sortOrder":4,"notes":"Off-peak rates"}
                ]
                """
            },
            new RateCardTemplate
            {
                Id = 2,
                Name = "2-Season Simple",
                ForType = InventoryType.Hotel,
                Description = "Peak and Regular seasons - for resorts with simple pricing",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Peak Season","monthStart":12,"dayStart":1,"monthEnd":2,"dayEnd":28,"sortOrder":1,"notes":"High demand period"},
                    {"name":"Regular Season","monthStart":3,"dayStart":1,"monthEnd":11,"dayEnd":30,"sortOrder":2,"notes":"Standard rates"}
                ]
                """
            },
            new RateCardTemplate
            {
                Id = 3,
                Name = "Year-Round Fixed",
                ForType = InventoryType.Hotel,
                Description = "Single rate all year - for properties with static pricing",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Standard Rate","monthStart":1,"dayStart":1,"monthEnd":12,"dayEnd":31,"sortOrder":1,"notes":"Fixed rate throughout the year"}
                ]
                """
            },
            new RateCardTemplate
            {
                Id = 4,
                Name = "Safari Lodge (5-Season)",
                ForType = InventoryType.Hotel,
                Description = "Green, Shoulder, High, Peak, and Festive - typical for African lodges",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Festive Season","monthStart":12,"dayStart":20,"monthEnd":1,"dayEnd":5,"sortOrder":1,"notes":"Christmas & New Year premium"},
                    {"name":"Peak Season","monthStart":7,"dayStart":1,"monthEnd":10,"dayEnd":31,"sortOrder":2,"notes":"Dry season - best wildlife viewing"},
                    {"name":"High Season","monthStart":6,"dayStart":1,"monthEnd":6,"dayEnd":30,"sortOrder":3,"notes":"Early dry season"},
                    {"name":"Shoulder Season","monthStart":11,"dayStart":1,"monthEnd":12,"dayEnd":19,"sortOrder":4,"notes":"Transition period"},
                    {"name":"Green Season","monthStart":1,"dayStart":6,"monthEnd":5,"dayEnd":31,"sortOrder":5,"notes":"Rainy season - lower rates"}
                ]
                """
            },
            
            // Flight Templates
            new RateCardTemplate
            {
                Id = 5,
                Name = "3-Class Airline",
                ForType = InventoryType.Flight,
                Description = "Economy, Business, and First Class tiers",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Economy Class","sortOrder":1},
                    {"name":"Business Class","sortOrder":2},
                    {"name":"First Class","sortOrder":3}
                ]
                """
            },
            new RateCardTemplate
            {
                Id = 6,
                Name = "Budget Airline",
                ForType = InventoryType.Flight,
                Description = "Economy only with fare types",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Basic Economy","sortOrder":1,"notes":"No baggage, no changes"},
                    {"name":"Standard Economy","sortOrder":2,"notes":"Includes baggage"},
                    {"name":"Flex Economy","sortOrder":3,"notes":"Changeable/refundable"}
                ]
                """
            },
            
            // Excursion Templates
            new RateCardTemplate
            {
                Id = 7,
                Name = "Adult/Child Pricing",
                ForType = InventoryType.Excursion,
                Description = "Standard adult and child rates",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Adult","sortOrder":1,"notes":"12+ years"},
                    {"name":"Child","sortOrder":2,"notes":"2-11 years"},
                    {"name":"Infant","sortOrder":3,"notes":"0-2 years (usually free)"}
                ]
                """
            },
            new RateCardTemplate
            {
                Id = 8,
                Name = "Group Tour Pricing",
                ForType = InventoryType.Excursion,
                Description = "Shared group vs private tour options",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Shared Group - Adult","sortOrder":1},
                    {"name":"Shared Group - Child","sortOrder":2},
                    {"name":"Private Tour (per person)","sortOrder":3},
                    {"name":"Private Tour (per vehicle)","sortOrder":4}
                ]
                """
            },
            
            // Transfer Templates
            new RateCardTemplate
            {
                Id = 9,
                Name = "Vehicle Fleet",
                ForType = InventoryType.Transfer,
                Description = "Standard vehicle types from sedan to coach",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Sedan (1-3 pax)","sortOrder":1},
                    {"name":"SUV (1-5 pax)","sortOrder":2},
                    {"name":"Van (1-7 pax)","sortOrder":3},
                    {"name":"Minibus (8-14 pax)","sortOrder":4},
                    {"name":"Coach (15-45 pax)","sortOrder":5}
                ]
                """
            },
            new RateCardTemplate
            {
                Id = 10,
                Name = "Luxury Transfers",
                ForType = InventoryType.Transfer,
                Description = "Premium and luxury vehicle options",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Executive Sedan","sortOrder":1,"notes":"Mercedes E-Class or similar"},
                    {"name":"Luxury SUV","sortOrder":2,"notes":"Range Rover or similar"},
                    {"name":"VIP Van","sortOrder":3,"notes":"Mercedes V-Class or similar"},
                    {"name":"Limousine","sortOrder":4,"notes":"Stretch limo"}
                ]
                """
            },
            
            // Visa Templates
            new RateCardTemplate
            {
                Id = 11,
                Name = "Visa Processing",
                ForType = InventoryType.Visa,
                Description = "Standard, Express, and Urgent processing tiers",
                IsSystem = true,
                CreatedAt = new DateTime(2025, 12, 3, 0, 0, 0, DateTimeKind.Utc),
                SeasonsJson = """
                [
                    {"name":"Standard Processing","sortOrder":1,"notes":"5-7 working days"},
                    {"name":"Express Processing","sortOrder":2,"notes":"2-3 working days"},
                    {"name":"Urgent Processing","sortOrder":3,"notes":"24-48 hours"}
                ]
                """
            }
        );
    }
}
