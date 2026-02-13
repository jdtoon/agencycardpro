using Microsoft.EntityFrameworkCore;
using AgencyCardPro.Modules.Clients.Data;
using AgencyCardPro.Modules.Email.Data;
using AgencyCardPro.Modules.Inventory.Data;
using AgencyCardPro.Modules.Quotes.Data;
using AgencyCardPro.Modules.RateCards.Data;
using AgencyCardPro.Modules.Settings.Data;

namespace AgencyCardPro.Data.Configurations;

/// <summary>
/// Extension methods to apply all entity configurations to the ModelBuilder.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Applies all entity configurations for the application.
    /// </summary>
    public static ModelBuilder ApplyAppConfigurations(this ModelBuilder modelBuilder)
    {
        MasterDataConfiguration.Configure(modelBuilder);
        InventoryConfiguration.Configure(modelBuilder);
        RateCardConfiguration.Configure(modelBuilder);
        QuoteConfiguration.Configure(modelBuilder);
        ClientConfiguration.Configure(modelBuilder);
        EmailConfiguration.Configure(modelBuilder);
        
        return modelBuilder;
    }
}
