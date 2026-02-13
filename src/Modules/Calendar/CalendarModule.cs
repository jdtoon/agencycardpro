using AgencyCardPro.Modules.Calendar.Services;
using AgencyCardPro.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace AgencyCardPro.Modules.Calendar;

public static class CalendarModule
{
    public static ModuleManifest Manifest => new(
        "Calendar",
        (services, _, _) => services.AddCalendarModule(),
        Array.Empty<Type>(),
        GetViewLocationMappings());

    private static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
        new Dictionary<string, (string ModuleName, string? SubFolder)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Calendar"] = ("Calendar", null)
        };

    public static IServiceCollection AddCalendarModule(this IServiceCollection services)
    {
        services.AddScoped<IOperationsCalendarService, OperationsCalendarService>();
        services.AddScoped<IOperationsCalendarExportService, OperationsCalendarExportService>();
        return services;
    }
}
