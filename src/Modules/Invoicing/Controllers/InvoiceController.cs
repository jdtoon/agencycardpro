using AgencyCardPro.Modules.Invoicing.Entities;
using AgencyCardPro.Modules.Invoicing.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgencyCardPro.Modules.Invoicing.Controllers;

[Authorize]
public class InvoiceController : Controller
{
    private readonly IInvoiceService _invoiceService;

    public InvoiceController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateFromBooking(int bookingId, InvoiceType type = InvoiceType.Full)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        
        try 
        {
            var invoice = await _invoiceService.CreateFromBookingAsync(bookingId, type, userId);
            // Return list partial to update UI via HTMX
            return RedirectToAction(nameof(ListForBooking), new { bookingId });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> ListForBooking(int bookingId)
    {
        var invoices = await _invoiceService.GetByBookingIdAsync(bookingId);
        ViewBag.BookingId = bookingId;
        return PartialView("_BookingInvoices", invoices);
    }

    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        try
        {
            var pdfBytes = await _invoiceService.GeneratePdfAsync(id);
            var invoice = await _invoiceService.GetByIdAsync(id);
            var filename = $"Invoice_{invoice?.InvoiceNumber ?? id.ToString()}.pdf";
            
            return File(pdfBytes, "application/pdf", filename);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> Issue(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";
        try
        {
            var invoice = await _invoiceService.IssueInvoiceAsync(id, userId);
            // Return updated list
            return RedirectToAction(nameof(ListForBooking), new { bookingId = invoice.BookingId });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
