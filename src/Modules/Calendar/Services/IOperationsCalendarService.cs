namespace AgencyCardPro.Modules.Calendar.Services;

public interface IOperationsCalendarService
{
    Task<OperationsDayDto> GetDayAsync(DateOnly date);
    Task<OperationsRangeDto> GetRangeAsync(DateOnly start, DateOnly end);
}

public record OperationsDayDto(
    DateOnly Date,
    List<OperationItemDto> Items
);

public record OperationsRangeDto(
    DateOnly Start,
    DateOnly End,
    List<OperationItemDto> Items
);

public record OperationItemDto(
    int BookingItemId,
    int BookingId,
    string BookingRef,
    string ServiceType,
    string ServiceName,
    DateOnly ServiceDate,
    DateOnly? EndDate,
    int? Nights,
    int ClientId,
    string ClientName,
    string? SupplierName,
    string SupplierStatus,
    int Pax,
    string? Description,
    string? SupplierReference,
    string? SupplierNotes,
    decimal CostPrice,
    decimal SellingPrice,
    string CostCurrencyCode,
    bool VoucherGenerated,
    bool VoucherSent,
    string? VoucherNumber,
    bool PaidToSupplier
);
