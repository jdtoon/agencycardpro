using AgencyCardPro.Modules.Bookings.Services;
using AgencyCardPro.Modules.Bookings.Events;
using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Bookings.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swap.Htmx;

namespace AgencyCardPro.Modules.Bookings.Controllers;

[Authorize]
public class BookingController : SwapController
{
    private readonly IBookingService _bookings;
    private readonly IBookingPaymentsService _payments;
    private readonly IRoomingListService _roomingList;

    public BookingController(IBookingService bookings, IBookingPaymentsService payments, IRoomingListService roomingList)
    {
        _bookings = bookings;
        _payments = payments;
        _roomingList = roomingList;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _bookings.GetRecentAsync();
        return SwapView("Index", items);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return SwapView("Create");
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateBookingDto dto)
    {
        if (!ModelState.IsValid)
        {
            return SwapResponse().WithErrorToast("Please fill in all required fields").Build();
        }

        var result = await _bookings.CreateBookingAsync(dto);
        if (!result.Success || result.Booking == null)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to create booking").Build();
        }

        return SwapResponse()
            .WithSuccessToast("Booking created")
            .WithNavigation($"/Booking/Details?id={result.Booking.Id}", target: ".main-content")
            .Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditModal(int id)
    {
        var booking = await _bookings.GetByIdAsync(id);
        if (booking == null) return NotFound();

        return SwapView("_EditBookingModal", booking);
    }

    [HttpPost]
    public async Task<IActionResult> Update([FromForm] int id, [FromForm] UpdateBookingDto dto)
    {
        if (!ModelState.IsValid)
        {
            return SwapResponse().WithErrorToast("Please fill in all required fields").Build();
        }

        var result = await _bookings.UpdateBookingAsync(id, dto);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to update booking").Build();
        }

        HttpContext.Items["bookingId"] = id;
        return SwapResponse()
            .WithSuccessToast("Booking updated")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId = id })
            .Build();
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var booking = await _bookings.GetByIdAsync(id);
        if (booking == null) return NotFound();

        var paymentTotals = await _payments.ComputeTotalsAsync(id);
        var headerModel = new BookingHeaderDto
        {
            Booking = booking,
            PaymentTotals = paymentTotals
        };
        
        ViewData["Booking"] = booking;
        return SwapView("Details", headerModel);
    }

    [HttpGet]
    public async Task<IActionResult> AddItemModal(int bookingId)
    {
        var booking = await _bookings.GetByIdAsync(bookingId);
        if (booking == null) return NotFound();

        return SwapView("_AddItemModal", bookingId);
    }

    [HttpGet]
    public async Task<IActionResult> ServiceItemOptions([FromQuery] string serviceType)
    {
        var items = new List<AgencyCardPro.Modules.Inventory.Entities.InventoryItem>();
        
        // Map service type to inventory type and fetch items
        if (!string.IsNullOrEmpty(serviceType) && serviceType != "Other")
        {
            var db = HttpContext.RequestServices.GetRequiredService<AgencyCardPro.Data.AppDbContext>();
            
            var inventoryType = serviceType switch
            {
                "Hotel" => AgencyCardPro.Modules.Inventory.Entities.InventoryType.Hotel,
                "Flight" => AgencyCardPro.Modules.Inventory.Entities.InventoryType.Flight,
                "Activity" => AgencyCardPro.Modules.Inventory.Entities.InventoryType.Excursion,
                "Transfer" => AgencyCardPro.Modules.Inventory.Entities.InventoryType.Transfer,
                _ => (AgencyCardPro.Modules.Inventory.Entities.InventoryType?)null
            };
            
            if (inventoryType.HasValue)
            {
                items = await db.InventoryItems
                    .Where(x => x.Type == inventoryType.Value)
                    .OrderBy(x => x.Name)
                    .ToListAsync();
            }
        }
        
        return PartialView("_ServiceItemOptions", (ServiceType: serviceType, Items: items));
    }

    [HttpPost]
    public async Task<IActionResult> AddItem([FromForm] int bookingId, [FromForm] AddBookingItemDto dto)
    {
        if (!ModelState.IsValid)
        {
            return SwapResponse().WithErrorToast("Please fill in all required fields").Build();
        }

        var result = await _bookings.AddBookingItemAsync(bookingId, dto);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to add item").Build();
        }

        HttpContext.Items["bookingId"] = bookingId;
        return SwapResponse()
            .WithSuccessToast("Service added")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId })
            .Build();
    }

    [HttpGet]
    public async Task<IActionResult> EditItemModal(int itemId, int bookingId)
    {
        var booking = await _bookings.GetByIdAsync(bookingId);
        if (booking == null) return NotFound();

        var item = booking.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null) return NotFound();

        return SwapView("_EditItemModal", item);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateItem([FromForm] int itemId, [FromForm] int bookingId, [FromForm] UpdateBookingItemDto dto)
    {
        if (!ModelState.IsValid)
        {
            return SwapResponse().WithErrorToast("Please fill in all required fields").Build();
        }

        var result = await _bookings.UpdateBookingItemAsync(itemId, dto);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to update item").Build();
        }

        HttpContext.Items["bookingId"] = bookingId;
        return SwapResponse()
            .WithSuccessToast("Service updated")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId })
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteItem([FromForm] int itemId, [FromForm] int bookingId)
    {
        var result = await _bookings.DeleteBookingItemAsync(bookingId, itemId);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to delete item").Build();
        }

        HttpContext.Items["bookingId"] = bookingId;
        return SwapResponse()
            .WithSuccessToast("Service deleted")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId })
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> ConvertFromQuote([FromForm] int quoteId)
    {
        var result = await _bookings.ConvertFromQuoteAsync(quoteId);
        if (!result.Success || result.Booking == null)
        {
            return SwapResponse()
                .WithErrorToast(result.ErrorMessage ?? "Unable to convert quote to booking")
                .Build();
        }

        return SwapResponse()
            .WithSuccessToast(result.AlreadyExisted ? "Booking already exists" : "Booking created")
            .WithNavigation($"/Booking/Details?id={result.Booking.Id}", target: ".main-content")
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> RequestSupplier([FromForm] int bookingId, [FromForm] int itemId)
    {
        // Phase 1: Requesting a supplier sends an email booking request.
        var result = await _bookings.SendBookingRequestAsync(bookingId, itemId, isReminder: false);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to send booking request").Build();
        }

        HttpContext.Items["bookingId"] = bookingId;
        return SwapResponse()
            .WithSuccessToast("Booking request sent")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId, itemId })
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> SendSupplierReminder([FromForm] int bookingId, [FromForm] int itemId)
    {
        var result = await _bookings.SendBookingRequestAsync(bookingId, itemId, isReminder: true);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to send reminder").Build();
        }

        HttpContext.Items["bookingId"] = bookingId;
        return SwapResponse()
            .WithSuccessToast("Reminder sent")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId, itemId })
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> GenerateVoucher([FromForm] int bookingId, [FromForm] int itemId)
    {
        var result = await _bookings.GenerateVoucherAsync(bookingId, itemId);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to generate voucher").Build();
        }

        HttpContext.Items["bookingId"] = bookingId;
        return SwapResponse()
            .WithSuccessToast("Voucher generated")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId, itemId })
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> SendVoucher([FromForm] int bookingId, [FromForm] int itemId)
    {
        var result = await _bookings.SendVoucherAsync(bookingId, itemId);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to send voucher").Build();
        }

        HttpContext.Items["bookingId"] = bookingId;
        return SwapResponse()
            .WithSuccessToast("Voucher sent")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId, itemId })
            .Build();
    }

    [HttpGet]
    public async Task<IActionResult> VoucherPreview(int itemId)
    {
        var pdf = await _bookings.GetVoucherPdfAsync(itemId);
        if (pdf == null)
        {
            return NotFound();
        }

        return File(pdf.Value.PdfBytes, "application/pdf", pdf.Value.FileName);
    }

    [HttpPost]
    public async Task<IActionResult> ConfirmSupplier([FromForm] int bookingId, [FromForm] int itemId)
    {
        var result = await _bookings.UpdateItemSupplierStatusAsync(bookingId, itemId, SupplierStatus.Confirmed);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to confirm supplier").Build();
        }

        HttpContext.Items["bookingId"] = bookingId;
        return SwapResponse()
            .WithSuccessToast("Supplier confirmed")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId, itemId })
            .Build();
    }

    [HttpPost]
    public async Task<IActionResult> DeclineSupplier([FromForm] int bookingId, [FromForm] int itemId)
    {
        var result = await _bookings.UpdateItemSupplierStatusAsync(bookingId, itemId, SupplierStatus.Declined);
        if (!result.Success)
        {
            return SwapResponse().WithErrorToast(result.ErrorMessage ?? "Unable to decline supplier").Build();
        }

        HttpContext.Items["bookingId"] = bookingId;
        return SwapResponse()
            .WithWarningToast("Supplier declined")
            .WithTrigger(BookingEvents.Bookingitem.Status.Changed, new { bookingId, itemId })
            .Build();
    }

    // ===== PARTIAL REFRESH ENDPOINTS =====

    [HttpGet]
    public async Task<IActionResult> BookingHeader(int id)
    {
        var booking = await _bookings.GetByIdAsync(id);
        if (booking == null) return NotFound();
        
        var paymentTotals = await _payments.ComputeTotalsAsync(id);
        var model = new BookingHeaderDto
        {
            Booking = booking,
            PaymentTotals = paymentTotals
        };
        
        return PartialView(BookingViews.Partials.BookingHeader, model);
    }

    [HttpGet]
    public async Task<IActionResult> BookingItems(int id)
    {
        var booking = await _bookings.GetByIdAsync(id);
        if (booking == null) return NotFound();
        return PartialView(BookingViews.Partials.BookingItems, booking);
    }

    // ===== PAYMENT TRACKING (Phase 3A) =====

    [HttpGet]
    public async Task<IActionResult> PaymentsList(int bookingId)
    {
        var payments = await _payments.ListForBookingAsync(bookingId);
        var totals = await _payments.ComputeTotalsAsync(bookingId);
        var model = new { Payments = payments, Totals = totals, BookingId = bookingId };
        return PartialView(BookingViews.Partials.BookingPayments, model);
    }

    [HttpGet]
    public async Task<IActionResult> AddPaymentModal(int bookingId)
    {
        var booking = await _bookings.GetByIdAsync(bookingId);
        if (booking == null) return NotFound();

        var model = (BookingId: bookingId, CurrencyCode: booking.SellingCurrencyCode);
        return PartialView(BookingViews.Partials.AddPaymentModal, model);
    }

    [HttpPost]
    public async Task<IActionResult> AddPayment([FromForm] int bookingId, [FromForm] AddPaymentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return SwapResponse().WithErrorToast("Please fill in all required fields").Build();
        }

        try
        {
            await _payments.AddAsync(bookingId, dto);

            HttpContext.Items["bookingId"] = bookingId;
            return SwapResponse()
                .WithSuccessToast("Payment recorded")
                .WithTrigger(BookingEvents.Booking.Payment.Changed, new { bookingId })
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast(ex.Message).Build();
        }
    }

    [HttpPost]
    public async Task<IActionResult> VoidPayment([FromForm] int bookingId, [FromForm] int paymentId)
    {
        var reason = Request.Form.TryGetValue("reason", out var reasonValue)
            ? reasonValue.ToString()
            : "Voided by user";

        try
        {
            var success = await _payments.VoidAsync(paymentId, reason);
            if (!success)
            {
                return SwapResponse().WithErrorToast("Payment not found").Build();
            }

            HttpContext.Items["bookingId"] = bookingId;
            return SwapResponse()
                .WithSuccessToast("Payment voided")
                .WithTrigger(BookingEvents.Booking.Payment.Changed, new { bookingId })
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast(ex.Message).Build();
        }
    }

    // ===== ROOMING LIST =====

    [HttpGet]
    public async Task<IActionResult> RoomingList(int bookingId)
    {
        var entries = await _roomingList.GetEntriesAsync(bookingId);
        ViewData["BookingId"] = bookingId;
        return SwapView("_RoomingList", entries);
    }

    [HttpPost]
    public async Task<IActionResult> AddRoomingListEntry([FromForm] int bookingId, [FromForm] RoomingListEntryDto dto)
    {
        try
        {
            await _roomingList.AddEntryAsync(bookingId, dto);

            HttpContext.Items["bookingId"] = bookingId;
            return SwapResponse()
                .WithSuccessToast("Guest added")
                .WithTrigger(BookingEvents.Booking.Roominglist.Changed, new { bookingId })
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast(ex.Message).Build();
        }
    }

    [HttpPost]
    public async Task<IActionResult> UpdateRoomingListEntry([FromForm] int id, [FromForm] RoomingListEntryDto dto)
    {
        try
        {
            var entry = await _roomingList.UpdateEntryAsync(id, dto);

            HttpContext.Items["bookingId"] = entry.BookingId;
            return SwapResponse()
                .WithSuccessToast("Guest updated")
                .WithTrigger(BookingEvents.Booking.Roominglist.Changed, new { bookingId = entry.BookingId })
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast(ex.Message).Build();
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteRoomingListEntry([FromForm] int id, [FromForm] int bookingId)
    {
        try
        {
            await _roomingList.DeleteEntryAsync(id);

            HttpContext.Items["bookingId"] = bookingId;
            return SwapResponse()
                .WithSuccessToast("Guest removed")
                .WithTrigger(BookingEvents.Booking.Roominglist.Changed, new { bookingId })
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast(ex.Message).Build();
        }
    }

    [HttpGet]
    public async Task<IActionResult> RoomingListCsv(int bookingId)
    {
        var booking = await _bookings.GetByIdAsync(bookingId);
        if (booking == null) return NotFound();

        var csv = await _roomingList.ExportCsvAsync(bookingId);
        var fileName = $"{booking.BookingRef}_RoomingList.csv";

        return File(csv, "text/csv", fileName);
    }

    [HttpGet]
    public IActionResult AddRoomingListEntryModal(int bookingId)
    {
        return SwapView("_RoomingListEntryModal", (bookingId, (RoomingListEntry?)null));
    }

    [HttpGet]
    public async Task<IActionResult> EditRoomingListEntryModal(int id, int bookingId)
    {
        var entry = await _roomingList.GetEntryAsync(id);
        if (entry == null) return NotFound();

        return SwapView("_RoomingListEntryModal", (bookingId, entry));
    }
}
