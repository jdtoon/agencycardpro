using AgencyCardPro.Modules.Calendar.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AgencyCardPro.Modules.Calendar;

public static class CalendarModule
{
    public static IReadOnlyDictionary<string, (string ModuleName, string? SubFolder)> GetViewLocationMappings() =>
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
