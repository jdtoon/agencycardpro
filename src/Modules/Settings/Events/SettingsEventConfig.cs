using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Settings.Events;

/// <summary>
/// Event configuration for the Settings module.
/// Configures toast notifications for settings CRUD operations.
/// </summary>
public class SettingsEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // Room Types
        events.When(SettingsEvents.Roomtype.Created)
              .SuccessToast("Room type created successfully");

        events.When(SettingsEvents.Roomtype.Updated)
              .SuccessToast("Room type updated");

        events.When(SettingsEvents.Roomtype.Deleted)
              .SuccessToast("Room type deleted");

        // Meal Plans
        events.When(SettingsEvents.Mealplan.Created)
              .SuccessToast("Meal plan created successfully");

        events.When(SettingsEvents.Mealplan.Updated)
              .SuccessToast("Meal plan updated");

        events.When(SettingsEvents.Mealplan.Deleted)
              .SuccessToast("Meal plan deleted");

        // Currencies
        events.When(SettingsEvents.Currency.Created)
              .SuccessToast("Currency created successfully");

        events.When(SettingsEvents.Currency.Deleted)
              .SuccessToast("Currency deleted");

        // Destinations
        events.When(SettingsEvents.Destination.Created)
              .SuccessToast("Destination created successfully");

        events.When(SettingsEvents.Destination.Updated)
              .SuccessToast("Destination updated");

        events.When(SettingsEvents.Destination.Deleted)
              .SuccessToast("Destination deleted");

        // Suppliers
        events.When(SettingsEvents.Supplier.Created)
              .SuccessToast("Supplier created successfully");

        events.When(SettingsEvents.Supplier.Updated)
              .SuccessToast("Supplier updated");

        events.When(SettingsEvents.Supplier.Deleted)
              .SuccessToast("Supplier deleted");

        // Rate Categories
        events.When(SettingsEvents.Ratecategory.Created)
              .SuccessToast("Rate category created successfully");

        events.When(SettingsEvents.Ratecategory.Updated)
              .SuccessToast("Rate category updated");

        events.When(SettingsEvents.Ratecategory.Deleted)
              .SuccessToast("Rate category deleted");
    }
}
