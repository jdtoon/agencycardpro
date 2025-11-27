using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Events;

public class SettingsEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // Room Types
        events.When(AppEvents.Settings.Roomtype.Created)
              .SuccessToast("Room type added!");

        events.When(AppEvents.Settings.Roomtype.Updated)
              .SuccessToast("Room type updated!");

        events.When(AppEvents.Settings.Roomtype.Deleted)
              .SuccessToast("Room type deleted!");

        // Meal Plans
        events.When(AppEvents.Settings.Mealplan.Created)
              .SuccessToast("Meal plan added!");

        events.When(AppEvents.Settings.Mealplan.Updated)
              .SuccessToast("Meal plan updated!");

        events.When(AppEvents.Settings.Mealplan.Deleted)
              .SuccessToast("Meal plan deleted!");

        // Currencies
        events.When(AppEvents.Settings.Currency.Created)
              .SuccessToast("Currency added!");

        events.When(AppEvents.Settings.Currency.Deleted)
              .SuccessToast("Currency deleted!");

        // Destinations
        events.When(AppEvents.Settings.Destination.Created)
              .SuccessToast("Destination added!");

        events.When(AppEvents.Settings.Destination.Updated)
              .SuccessToast("Destination updated!");

        events.When(AppEvents.Settings.Destination.Deleted)
              .SuccessToast("Destination deleted!");

        // Suppliers
        events.When(AppEvents.Settings.Supplier.Created)
              .SuccessToast("Supplier added!");

        events.When(AppEvents.Settings.Supplier.Updated)
              .SuccessToast("Supplier updated!");

        events.When(AppEvents.Settings.Supplier.Deleted)
              .SuccessToast("Supplier deleted!");

        // Rate Categories
        events.When(AppEvents.Settings.Ratecategory.Created)
              .SuccessToast("Rate category added!");

        events.When(AppEvents.Settings.Ratecategory.Updated)
              .SuccessToast("Rate category updated!");

        events.When(AppEvents.Settings.Ratecategory.Deleted)
              .SuccessToast("Rate category deleted!");
    }
}
