using AgencyCardPro.Modules.Calendar.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AgencyCardPro.Modules.Calendar;

public static class CalendarModule
{
    public static IServiceCollection AddCalendarModule(this IServiceCollection services)
    {
        services.AddScoped<IOperationsCalendarService, OperationsCalendarService>();
        services.AddScoped<IOperationsCalendarExportService, OperationsCalendarExportService>();
        return services;
    }
}
