namespace AgencyCardPro.Infrastructure;

public delegate IServiceCollection ModuleServiceRegistration(
    IServiceCollection services,
    IConfiguration configuration,
    IWebHostEnvironment environment);

public sealed record ModuleManifest(
    string Name,
    ModuleServiceRegistration RegisterServices,
    IReadOnlyList<Type> EventConfigurations,
    IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> ViewLocationMappings);