using AgencyCardPro.Data;
using AgencyCardPro.Modules.Settings.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Swap.Htmx;
using Swap.Htmx.Events;

namespace AgencyCardPro.Modules.Settings.Events;

/// <summary>
/// Event configuration for the Settings module.
/// Configures toast notifications and UI updates for settings CRUD operations.
/// </summary>
public class SettingsEventConfig : ISwapEventConfiguration
{
    public void Configure(SwapEventBusOptions events)
    {
        // Room Types
        events.When(SettingsEvents.Roomtype.Created)
              .RefreshPartialAsync("room-types-list", SettingsViews.Partials.RoomTypesList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.RoomTypes.OrderBy(x => x.SortOrder).ToListAsync();
                  })
              .SuccessToast("Room type created successfully");

        events.When(SettingsEvents.Roomtype.Updated)
              .RefreshPartialAsync("room-types-list", SettingsViews.Partials.RoomTypesList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.RoomTypes.OrderBy(x => x.SortOrder).ToListAsync();
                  })
              .SuccessToast("Room type updated");

        events.When(SettingsEvents.Roomtype.Deleted)
              .RefreshPartialAsync("room-types-list", SettingsViews.Partials.RoomTypesList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.RoomTypes.OrderBy(x => x.SortOrder).ToListAsync();
                  })
              .SuccessToast("Room type deleted");

        // Meal Plans
        events.When(SettingsEvents.Mealplan.Created)
              .RefreshPartialAsync("meal-plans-list", SettingsViews.Partials.MealPlansList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.MealPlans.OrderBy(x => x.SortOrder).ToListAsync();
                  })
              .SuccessToast("Meal plan created successfully");

        events.When(SettingsEvents.Mealplan.Updated)
              .RefreshPartialAsync("meal-plans-list", SettingsViews.Partials.MealPlansList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.MealPlans.OrderBy(x => x.SortOrder).ToListAsync();
                  })
              .SuccessToast("Meal plan updated");

        events.When(SettingsEvents.Mealplan.Deleted)
              .RefreshPartialAsync("meal-plans-list", SettingsViews.Partials.MealPlansList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.MealPlans.OrderBy(x => x.SortOrder).ToListAsync();
                  })
              .SuccessToast("Meal plan deleted");

        // Currencies
        events.When(SettingsEvents.Currency.Created)
              .RefreshPartialAsync("currencies-list", SettingsViews.Partials.CurrenciesList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.Currencies.OrderBy(x => x.Code).ToListAsync();
                  })
              .SuccessToast("Currency created successfully");

        events.When(SettingsEvents.Currency.Deleted)
              .RefreshPartialAsync("currencies-list", SettingsViews.Partials.CurrenciesList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.Currencies.OrderBy(x => x.Code).ToListAsync();
                  })
              .SuccessToast("Currency deleted");

        // Destinations
        events.When(SettingsEvents.Destination.Created)
              .RefreshPartialAsync("destinations-list", SettingsViews.Partials.DestinationsList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.Destinations.OrderBy(x => x.Name).ToListAsync();
                  })
              .SuccessToast("Destination created successfully");

        events.When(SettingsEvents.Destination.Updated)
              .RefreshPartialAsync("destinations-list", SettingsViews.Partials.DestinationsList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.Destinations.OrderBy(x => x.Name).ToListAsync();
                  })
              .SuccessToast("Destination updated");

        events.When(SettingsEvents.Destination.Deleted)
              .RefreshPartialAsync("destinations-list", SettingsViews.Partials.DestinationsList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.Destinations.OrderBy(x => x.Name).ToListAsync();
                  })
              .SuccessToast("Destination deleted");

        // Suppliers
        events.When(SettingsEvents.Supplier.Created)
              .RefreshPartialAsync("suppliers-list", SettingsViews.Partials.SuppliersList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.Suppliers.OrderBy(x => x.Name).ToListAsync();
                  })
              .SuccessToast("Supplier created successfully");

        events.When(SettingsEvents.Supplier.Updated)
              .RefreshPartialAsync("suppliers-list", SettingsViews.Partials.SuppliersList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.Suppliers.OrderBy(x => x.Name).ToListAsync();
                  })
              .SuccessToast("Supplier updated");

        events.When(SettingsEvents.Supplier.Deleted)
              .RefreshPartialAsync("suppliers-list", SettingsViews.Partials.SuppliersList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.Suppliers.OrderBy(x => x.Name).ToListAsync();
                  })
              .SuccessToast("Supplier deleted");

        // Rate Categories
        events.When(SettingsEvents.Ratecategory.Created)
              .RefreshPartialAsync("rate-categories-list", SettingsViews.Partials.RateCategoriesList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      // Rate categories are filtered by type in the view - need to get the type from somewhere
                      return await db.RateCategories.OrderBy(x => x.SortOrder).ToListAsync();
                  })
              .SuccessToast("Rate category created successfully");

        events.When(SettingsEvents.Ratecategory.Updated)
              .RefreshPartialAsync("rate-categories-list", SettingsViews.Partials.RateCategoriesList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.RateCategories.OrderBy(x => x.SortOrder).ToListAsync();
                  })
              .SuccessToast("Rate category updated");

        events.When(SettingsEvents.Ratecategory.Deleted)
              .RefreshPartialAsync("rate-categories-list", SettingsViews.Partials.RateCategoriesList,
                  async ctx =>
                  {
                      var db = ctx.RequestServices.GetRequiredService<AppDbContext>();
                      return await db.RateCategories.OrderBy(x => x.SortOrder).ToListAsync();
                  })
              .SuccessToast("Rate category deleted");
    }
}
