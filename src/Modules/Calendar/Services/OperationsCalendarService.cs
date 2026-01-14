using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Calendar.Services;

public class OperationsCalendarService : IOperationsCalendarService
{
    private readonly AppDbContext _db;

    public OperationsCalendarService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<OperationsDayDto> GetDayAsync(DateOnly date)
    {
        var items = await _db.BookingItems
            .Include(i => i.Booking)
                .ThenInclude(b => b!.Client)
            .Include(i => i.Supplier)
            .Where(i => 
                i.ServiceDate.HasValue && (
                    // Service starts on this date
                    i.ServiceDate == date ||
                    // Or this date falls within a multi-day service (e.g., hotel stays)
                    (i.EndDate.HasValue && i.ServiceDate <= date && i.EndDate >= date)))
            .OrderBy(i => i.ServiceDate)
                .ThenBy(i => i.ServiceType)
            .Select(i => new OperationItemDto(
                i.Id,
                i.BookingId,
                i.Booking!.BookingRef,
                i.ServiceType.ToString(),
                i.ServiceName,
                i.ServiceDate!.Value,
                i.EndDate,
                i.Nights,
                i.Booking!.Client!.Id,
                i.Booking!.Client!.Name,
                i.Supplier != null ? i.Supplier.Name : null,
                i.SupplierStatus.ToString(),
                i.Pax,
                i.Description,
                i.SupplierReference,
                i.SupplierNotes,
                i.CostPrice,
                i.SellingPrice,
                i.CostCurrencyCode,
                i.VoucherGenerated,
                i.VoucherSent,
                i.VoucherNumber,
                i.PaidToSupplier
            ))
            .ToListAsync();

        return new OperationsDayDto(date, items);
    }

    public async Task<OperationsRangeDto> GetRangeAsync(DateOnly start, DateOnly end)
    {
        var items = await _db.BookingItems
            .Include(i => i.Booking)
                .ThenInclude(b => b!.Client)
            .Include(i => i.Supplier)
            .Where(i => 
                i.ServiceDate.HasValue && (
                    // Service date falls within range
                    (i.ServiceDate >= start && i.ServiceDate <= end) ||
                    // Or range overlaps with multi-day service
                    (i.EndDate.HasValue && i.ServiceDate <= end && i.EndDate >= start)))
            .OrderBy(i => i.ServiceDate)
                .ThenBy(i => i.ServiceType)
            .Select(i => new OperationItemDto(
                i.Id,
                i.BookingId,
                i.Booking!.BookingRef,
                i.ServiceType.ToString(),
                i.ServiceName,
                i.ServiceDate!.Value,
                i.EndDate,
                i.Nights,
                i.Booking!.Client!.Id,
                i.Booking!.Client!.Name,
                i.Supplier != null ? i.Supplier.Name : null,
                i.SupplierStatus.ToString(),
                i.Pax,
                i.Description,
                i.SupplierReference,
                i.SupplierNotes,
                i.CostPrice,
                i.SellingPrice,
                i.CostCurrencyCode,
                i.VoucherGenerated,
                i.VoucherSent,
                i.VoucherNumber,
                i.PaidToSupplier
            ))
            .ToListAsync();

        return new OperationsRangeDto(start, end, items);
    }
}
