using Microsoft.EntityFrameworkCore;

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
        QuotePdfTemplateConfiguration.Configure(modelBuilder);
        
        return modelBuilder;
    }
}
