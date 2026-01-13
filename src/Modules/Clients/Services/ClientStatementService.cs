using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.Clients.Services;

public interface IClientStatementService
{
    Task<ClientStatementDto> GetStatementAsync(int clientId, DateTime asOfDate);
    Task<ClientAgingDto> GetAgingAsync(int clientId, DateTime asOfDate);
}

public class ClientStatementService : IClientStatementService
{
    private readonly AppDbContext _db;

    public ClientStatementService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ClientStatementDto> GetStatementAsync(int clientId, DateTime asOfDate)
    {
        var client = await _db.Clients.FindAsync(clientId);
        if (client == null)
            throw new InvalidOperationException($"Client {clientId} not found");

        // Get all bookings for this client up to asOfDate
        var bookings = await _db.Bookings
            .Where(b => b.ClientId == clientId && b.CreatedAt.Date <= asOfDate.Date)
            .OrderBy(b => b.CreatedAt)
            .ToListAsync();

        // Get all payments for this client up to asOfDate
        var payments = await _db.BookingPayments
            .Include(p => p.Booking)
            .Where(p => p.Booking.ClientId == clientId 
                     && p.PaymentDate <= DateOnly.FromDateTime(asOfDate)
                     && !p.IsVoided)
            .OrderBy(p => p.PaymentDate)
            .ToListAsync();

        // Build statement rows
        var rows = new List<ClientStatementRowDto>();
        decimal runningBalance = 0;

        // Combine and sort all transactions by date
        var allTransactions = new List<(DateTime Date, string Type, object Data)>();
        
        foreach (var booking in bookings)
        {
            allTransactions.Add((booking.CreatedAt, "Booking", booking));
        }
        
        foreach (var payment in payments)
        {
            allTransactions.Add((payment.PaymentDate.ToDateTime(TimeOnly.MinValue), "Payment", payment));
        }

        foreach (var transaction in allTransactions.OrderBy(t => t.Date))
        {
            if (transaction.Type == "Booking")
            {
                var booking = (Booking)transaction.Data;
                runningBalance += booking.TotalSelling;
                rows.Add(new ClientStatementRowDto
                {
                    Date = booking.CreatedAt,
                    Reference = booking.BookingRef,
                    Description = $"Booking - {booking.Pax} pax",
                    Debit = booking.TotalSelling,
                    Credit = 0,
                    Balance = runningBalance
                });
            }
            else if (transaction.Type == "Payment")
            {
                var payment = (BookingPayment)transaction.Data;
                var amount = payment.Type == PaymentType.Refund 
                    ? -payment.Amount  // Refunds increase balance (we owe client)
                    : payment.Amount;  // Payments decrease balance
                    
                runningBalance -= amount;
                
                rows.Add(new ClientStatementRowDto
                {
                    Date = payment.PaymentDate.ToDateTime(TimeOnly.MinValue),
                    Reference = payment.Booking!.BookingRef,
                    Description = payment.Type == PaymentType.Refund 
                        ? $"Refund - {payment.Method}"
                        : $"Payment - {payment.Method}",
                    Debit = 0,
                    Credit = amount,
                    Balance = runningBalance
                });
            }
        }

        var aging = await GetAgingAsync(clientId, asOfDate);

        return new ClientStatementDto
        {
            ClientId = clientId,
            ClientName = client.Name,
            AsOfDate = asOfDate,
            Rows = rows,
            Aging = aging,
            CurrencyCode = bookings.FirstOrDefault()?.SellingCurrencyCode ?? "USD"
        };
    }

    public async Task<ClientAgingDto> GetAgingAsync(int clientId, DateTime asOfDate)
    {
        // Get all unpaid bookings for this client up to asOfDate
        var bookings = await _db.Bookings
            .Where(b => b.ClientId == clientId && b.CreatedAt.Date <= asOfDate.Date)
            .ToListAsync();

        // Get all payments for these bookings
        var paymentsByBooking = await _db.BookingPayments
            .Where(p => p.Booking.ClientId == clientId 
                     && p.PaymentDate <= DateOnly.FromDateTime(asOfDate)
                     && !p.IsVoided)
            .GroupBy(p => p.BookingId)
            .Select(g => new
            {
                BookingId = g.Key,
                TotalPaid = g.Sum(p => p.Type == PaymentType.Refund ? -p.Amount : p.Amount)
            })
            .ToDictionaryAsync(x => x.BookingId, x => x.TotalPaid);

        decimal current = 0;
        decimal days31To60 = 0;
        decimal days61To90 = 0;
        decimal over90 = 0;

        foreach (var booking in bookings)
        {
            var totalPaid = paymentsByBooking.GetValueOrDefault(booking.Id, 0);
            var outstanding = booking.TotalSelling - totalPaid;
            
            if (outstanding <= 0) continue; // Skip if fully paid

            var daysOld = (asOfDate - booking.CreatedAt).Days;

            if (daysOld <= 30)
                current += outstanding;
            else if (daysOld <= 60)
                days31To60 += outstanding;
            else if (daysOld <= 90)
                days61To90 += outstanding;
            else
                over90 += outstanding;
        }

        var total = current + days31To60 + days61To90 + over90;

        return new ClientAgingDto
        {
            Current = current,
            Days31To60 = days31To60,
            Days61To90 = days61To90,
            Over90 = over90,
            Total = total,
            CurrencyCode = bookings.FirstOrDefault()?.SellingCurrencyCode ?? "USD"
        };
    }
}
