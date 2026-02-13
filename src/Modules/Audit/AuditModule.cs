using AgencyCardPro.Modules.Audit.Data;
using AgencyCardPro.Modules.Audit.Events;
using AgencyCardPro.Modules.Audit.Services;
using AgencyCardPro.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Audit;

/// <summary>
/// Module registration for Audit functionality.
/// </summary>
public static class AuditModule
{
    public static ModuleManifest Manifest => new(
        "Audit",
        (services, configuration, _) => services.AddAuditModule(configuration),
        GetSwapEventConfigurations(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Audit"] = ("Audit", null)
        };

    private static IReadOnlyList<Type> GetSwapEventConfigurations() =>
        new[] { typeof(AuditEventConfig) };

    /// <summary>
    /// Registers audit module services with the DI container.
    /// </summary>
    public static IServiceCollection AddAuditModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure audit settings
        services.Configure<AuditSettings>(configuration.GetSection(AuditSettings.SectionName));
        
        // Register the separate audit database context
        var auditConnectionString = configuration.GetConnectionString("AuditConnection") 
            ?? "Data Source=audit.db";
            
        services.AddDbContext<AuditDbContext>(options =>
            options.UseSqlite(auditConnectionString));
        
        // Register audit service as singleton (holds the queues)
        services.AddSingleton<AuditService>();
        services.AddSingleton<IAuditService>(sp => sp.GetRequiredService<AuditService>());
        
        // Register the EF Core interceptor
        services.AddScoped<AuditSaveChangesInterceptor>();
        
        // Register background services
        services.AddHostedService<AuditBackgroundService>();
        services.AddHostedService<AuditArchivalService>();
        
        return services;
    }
    
    /// <summary>
    /// Ensures the audit database is created and migrated.
    /// Call this during application startup.
    /// </summary>
    public static async Task InitializeAuditDatabaseAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AuditDbContext>();
        
        // Ensure database is created
        await dbContext.Database.EnsureCreatedAsync();
        
        // Enable WAL mode for better concurrent read performance
        await dbContext.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");
    }
}
