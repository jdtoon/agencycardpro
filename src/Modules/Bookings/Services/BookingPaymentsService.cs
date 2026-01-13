using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Bookings.Services;

public interface IBookingPaymentsService
{
    Task<BookingPayment> AddAsync(int bookingId, AddPaymentDto dto);
    Task<bool> VoidAsync(int paymentId, string reason);
    Task<List<BookingPaymentDto>> ListForBookingAsync(int bookingId);
    Task<PaymentTotalsDto> ComputeTotalsAsync(int bookingId);
}

public class BookingPaymentsService : IBookingPaymentsService
{
    private readonly AppDbContext _db;

    public BookingPaymentsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<BookingPayment> AddAsync(int bookingId, AddPaymentDto dto)
    {
        // Get booking to validate currency
        var booking = await _db.Bookings.FindAsync(bookingId);
        if (booking == null)
            throw new InvalidOperationException($"Booking {bookingId} not found");

        var payment = new BookingPayment
        {
            BookingId = bookingId,
            Type = dto.Type,
            Method = dto.Method,
            Amount = dto.Amount,
            CurrencyCode = booking.SellingCurrencyCode, // Always use booking's currency
            PaymentDate = dto.PaymentDate,
            Reference = dto.Reference,
            Notes = dto.Notes
        };

        _db.BookingPayments.Add(payment);
        await _db.SaveChangesAsync();

        return payment;
    }

    public async Task<bool> VoidAsync(int paymentId, string reason)
    {
        var payment = await _db.BookingPayments.FindAsync(paymentId);
        if (payment == null)
            return false;

        if (payment.IsVoided)
            throw new InvalidOperationException("Payment is already voided");

        payment.IsVoided = true;
        payment.VoidedAt = DateTime.UtcNow;
        payment.VoidedReason = reason;
        payment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<BookingPaymentDto>> ListForBookingAsync(int bookingId)
    {
        return await _db.BookingPayments
            .Where(p => p.BookingId == bookingId)
            .OrderBy(p => p.PaymentDate)
            .ThenBy(p => p.CreatedAt)
            .Select(p => new BookingPaymentDto
            {
                Id = p.Id,
                Type = p.Type,
                Method = p.Method,
                Amount = p.Amount,
                CurrencyCode = p.CurrencyCode,
                PaymentDate = p.PaymentDate,
                Reference = p.Reference,
                Notes = p.Notes,
                IsVoided = p.IsVoided,
                VoidedAt = p.VoidedAt,
                VoidedReason = p.VoidedReason,
                CreatedAt = p.CreatedAt,
                CreatedByUserName = p.CreatedBy != null ? p.CreatedBy.FullName : null
            })
            .ToListAsync();
    }

    public async Task<PaymentTotalsDto> ComputeTotalsAsync(int bookingId)
    {
        var booking = await _db.Bookings.FindAsync(bookingId);
        if (booking == null)
            throw new InvalidOperationException($"Booking {bookingId} not found");

        // Sum all non-voided payments
        // Refunds reduce the total paid
        var payments = await _db.BookingPayments
            .Where(p => p.BookingId == bookingId && !p.IsVoided)
            .ToListAsync();

        decimal totalPaid = 0;
        foreach (var payment in payments)
        {
            if (payment.Type == PaymentType.Refund)
                totalPaid -= payment.Amount; // Refunds reduce total paid
            else
                totalPaid += payment.Amount;
        }

        var bookingTotal = booking.TotalSelling;
        var outstanding = bookingTotal - totalPaid;

        return new PaymentTotalsDto
        {
            TotalPaid = totalPaid,
            TotalOutstanding = outstanding,
            BookingTotal = bookingTotal,
            CurrencyCode = booking.SellingCurrencyCode
        };
    }
}
