using Swap.Htmx.Attributes;

namespace AgencyCardPro.Modules.Settings.Events;

/// <summary>
/// Settings module events for master data operations.
/// </summary>
[SwapEventSource]
public static partial class SettingsEvents
{
    // Room Types
    public const string Roomtype_Created = "roomtype.created";
    public const string Roomtype_Updated = "roomtype.updated";
    public const string Roomtype_Deleted = "roomtype.deleted";
    
    // Meal Plans
    public const string Mealplan_Created = "mealplan.created";
    public const string Mealplan_Updated = "mealplan.updated";
    public const string Mealplan_Deleted = "mealplan.deleted";
    
    // Currencies
    public const string Currency_Created = "currency.created";
    public const string Currency_Updated = "currency.updated";
    public const string Currency_Deleted = "currency.deleted";
    
    // Destinations
    public const string Destination_Created = "destination.created";
    public const string Destination_Updated = "destination.updated";
    public const string Destination_Deleted = "destination.deleted";
    
    // Suppliers
    public const string Supplier_Created = "supplier.created";
    public const string Supplier_Updated = "supplier.updated";
    public const string Supplier_Deleted = "supplier.deleted";
    
    // Rate Categories
    public const string Ratecategory_Created = "ratecategory.created";
    public const string Ratecategory_Updated = "ratecategory.updated";
    public const string Ratecategory_Deleted = "ratecategory.deleted";
    
    // Pricing Tiers (Phase 2D)
    public const string Pricingtier_Created = "pricingtier.created";
    public const string Pricingtier_Updated = "pricingtier.updated";
    public const string Pricingtier_Deleted = "pricingtier.deleted";
}
