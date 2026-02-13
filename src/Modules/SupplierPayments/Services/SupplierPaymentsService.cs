using AgencyCardPro.Data;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.SupplierPayments.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.SupplierPayments.Services;

public class SupplierPaymentsService : ISupplierPaymentsService
{
    private readonly AppDbContext _context;

    public SupplierPaymentsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<SupplierOutstandingDto>> GetOutstandingBySuppliersAsync()
    {
        // Get all booking items with their allocations grouped by supplier
        var supplierData = await _context.BookingItems
            .Where(bi => bi.SupplierId != null)
            .Include(bi => bi.Supplier)
            .GroupBy(bi => new { bi.SupplierId, bi.Supplier!.Name, bi.CostCurrencyCode })
            .Select(g => new
            {
                g.Key.SupplierId,
                g.Key.Name,
                g.Key.CostCurrencyCode,
                Items = g.Select(bi => new
                {
                    bi.Id,
                    bi.CostPrice,
                    bi.Quantity
                }).ToList()
            })
            .ToListAsync();

        // Get all allocations to compute paid amounts
        var allAllocations = await _context.SupplierPaymentAllocations
            .GroupBy(a => a.BookingItemId)
            .Select(g => new
            {
                BookingItemId = g.Key,
                TotalAllocated = g.Sum(a => a.Amount)
            })
            .ToDictionaryAsync(x => x.BookingItemId, x => x.TotalAllocated);

        var result = new List<SupplierOutstandingDto>();

        foreach (var supplier in supplierData)
        {
            decimal totalOwed = 0;
            decimal totalPaid = 0;
            int unpaidCount = 0;

            foreach (var item in supplier.Items)
            {
                var itemCost = item.CostPrice * item.Quantity;
                totalOwed += itemCost;

                if (allAllocations.TryGetValue(item.Id, out var allocated))
                {
                    totalPaid += allocated;
                }

                if (!allAllocations.ContainsKey(item.Id) || allAllocations[item.Id] < itemCost)
                {
                    unpaidCount++;
                }
            }

            result.Add(new SupplierOutstandingDto
            {
                SupplierId = supplier.SupplierId!.Value,
                SupplierName = supplier.Name,
                TotalOwed = totalOwed,
                TotalPaid = totalPaid,
                Outstanding = totalOwed - totalPaid,
                CurrencyCode = supplier.CostCurrencyCode,
                UnpaidItemsCount = unpaidCount
            });
        }

        return result.OrderByDescending(x => x.Outstanding).ToList();
    }

    public async Task<SupplierPayableDetailDto?> GetSupplierPayableDetailAsync(int supplierId)
    {
        var supplier = await _context.Suppliers.FindAsync(supplierId);
        if (supplier == null) return null;

        // Get all booking items for this supplier
        var items = await _context.BookingItems
            .Where(bi => bi.SupplierId == supplierId)
            .Include(bi => bi.Booking)
            .OrderByDescending(bi => bi.ServiceDate)
            .ToListAsync();

        // Get allocations for these items
        var itemIds = items.Select(i => i.Id).ToList();
        var allocations = await _context.SupplierPaymentAllocations
            .Where(a => itemIds.Contains(a.BookingItemId))
            .GroupBy(a => a.BookingItemId)
            .Select(g => new
            {
                BookingItemId = g.Key,
                TotalAllocated = g.Sum(a => a.Amount)
            })
            .ToDictionaryAsync(x => x.BookingItemId, x => x.TotalAllocated);

        // Get payments for this supplier
        var payments = await _context.SupplierPayments
            .Where(sp => sp.SupplierId == supplierId)
            .Include(sp => sp.Allocations)
                .ThenInclude(a => a.BookingItem)
            .OrderByDescending(sp => sp.PaymentDate)
            .ToListAsync();

        var itemDtos = items.Select(item =>
        {
            var itemCost = item.CostPrice * item.Quantity;
            var allocated = allocations.GetValueOrDefault(item.Id, 0);
            var outstanding = itemCost - allocated;

            return new BookingItemPayableDto
            {
                Id = item.Id,
                BookingId = item.BookingId,
                BookingRef = item.Booking?.BookingRef ?? "",
                ServiceName = item.ServiceName,
                ServiceDate = item.ServiceDate,
                CostPrice = itemCost,
                CurrencyCode = item.CostCurrencyCode,
                AllocatedAmount = allocated,
                Outstanding = outstanding,
                IsPaid = outstanding <= 0.01m // Allow for rounding
            };
        }).ToList();

        var paymentDtos = payments.Select(p => new SupplierPaymentDto
        {
            Id = p.Id,
            PaymentDate = p.PaymentDate,
            Amount = p.Amount,
            CurrencyCode = p.CurrencyCode,
            Reference = p.Reference,
            Notes = p.Notes,
            Allocations = p.Allocations.Select(a => new AllocationDto
            {
                BookingItemId = a.BookingItemId,
                ServiceName = a.BookingItem?.ServiceName ?? "",
                Amount = a.Amount
            }).ToList()
        }).ToList();

        var totalOwed = itemDtos.Sum(i => i.CostPrice);
        var totalPaid = itemDtos.Sum(i => i.AllocatedAmount);

        return new SupplierPayableDetailDto
        {
            SupplierId = supplierId,
            SupplierName = supplier.Name,
            Items = itemDtos,
            Payments = paymentDtos,
            TotalOwed = totalOwed,
            TotalPaid = totalPaid,
            Outstanding = totalOwed - totalPaid,
            CurrencyCode = items.FirstOrDefault()?.CostCurrencyCode ?? "USD"
        };
    }

    public async Task<SupplierPayment> RecordPaymentAsync(RecordSupplierPaymentDto dto)
    {
        // Validate allocations
        var itemIds = dto.Allocations.Select(a => a.BookingItemId).ToList();
        var items = await _context.BookingItems
            .Where(bi => itemIds.Contains(bi.Id) && bi.SupplierId == dto.SupplierId)
            .ToListAsync();

        if (items.Count != itemIds.Count)
        {
            throw new InvalidOperationException("One or more booking items not found or don't belong to this supplier");
        }

        // Check for over-allocation
        var existingAllocations = await _context.SupplierPaymentAllocations
            .Where(a => itemIds.Contains(a.BookingItemId))
            .GroupBy(a => a.BookingItemId)
            .Select(g => new { BookingItemId = g.Key, Total = g.Sum(a => a.Amount) })
            .ToDictionaryAsync(x => x.BookingItemId, x => x.Total);

        foreach (var allocation in dto.Allocations)
        {
            var item = items.First(i => i.Id == allocation.BookingItemId);
            var itemCost = item.CostPrice * item.Quantity;
            var existingTotal = existingAllocations.GetValueOrDefault(allocation.BookingItemId, 0);
            var newTotal = existingTotal + allocation.Amount;

            if (newTotal > itemCost + 0.01m) // Allow for rounding
            {
                throw new InvalidOperationException($"Cannot allocate {allocation.Amount:C} to {item.ServiceName}. " +
                    $"Item cost is {itemCost:C}, already allocated {existingTotal:C}");
            }
        }

        // Create payment
        var payment = new SupplierPayment
        {
            SupplierId = dto.SupplierId,
            PaymentDate = dto.PaymentDate,
            Amount = dto.Amount,
            CurrencyCode = dto.CurrencyCode,
            Reference = dto.Reference,
            Notes = dto.Notes
        };

        _context.SupplierPayments.Add(payment);
        await _context.SaveChangesAsync();

        // Create allocations
        foreach (var allocationDto in dto.Allocations)
        {
            var allocation = new SupplierPaymentAllocation
            {
                SupplierPaymentId = payment.Id,
                BookingItemId = allocationDto.BookingItemId,
                Amount = allocationDto.Amount
            };
            _context.SupplierPaymentAllocations.Add(allocation);
        }

        await _context.SaveChangesAsync();

        return payment;
    }

    public async Task<SupplierBalanceDto> ComputeSupplierBalanceAsync(int supplierId)
    {
        var supplier = await _context.Suppliers.FindAsync(supplierId);
        if (supplier == null)
        {
            throw new InvalidOperationException("Supplier not found");
        }

        var items = await _context.BookingItems
            .Where(bi => bi.SupplierId == supplierId)
            .ToListAsync();

        var itemIds = items.Select(i => i.Id).ToList();
        var allocations = await _context.SupplierPaymentAllocations
            .Where(a => itemIds.Contains(a.BookingItemId))
            .SumAsync(a => a.Amount);

        var totalOwed = items.Sum(i => i.CostPrice * i.Quantity);

        return new SupplierBalanceDto
        {
            SupplierId = supplierId,
            SupplierName = supplier.Name,
            TotalOwed = totalOwed,
            TotalPaid = allocations,
            Outstanding = totalOwed - allocations,
            CurrencyCode = items.FirstOrDefault()?.CostCurrencyCode ?? "USD"
        };
    }
}
