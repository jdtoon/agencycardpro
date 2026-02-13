using AgencyCardPro.Modules.SupplierPayments.Events;
using AgencyCardPro.Modules.SupplierPayments.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Modules.SupplierPayments.Controllers;

[Authorize]
public class SupplierPaymentsController : SwapController
{
    private readonly ISupplierPaymentsService _supplierPayments;

    public SupplierPaymentsController(ISupplierPaymentsService supplierPayments)
    {
        _supplierPayments = supplierPayments;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var suppliers = await _supplierPayments.GetOutstandingBySuppliersAsync();
        return SwapView("Index", suppliers);
    }

    [HttpGet]
    public async Task<IActionResult> Supplier(int id)
    {
        var detail = await _supplierPayments.GetSupplierPayableDetailAsync(id);
        if (detail == null) return NotFound();

        return SwapView("Supplier", detail);
    }

    [HttpGet]
    public async Task<IActionResult> SupplierPayables(int supplierId)
    {
        var detail = await _supplierPayments.GetSupplierPayableDetailAsync(supplierId);
        if (detail == null) return NotFound();

        return SwapView("_SupplierPayables", detail);
    }

    [HttpGet]
    public async Task<IActionResult> RecordPaymentModal(int supplierId)
    {
        var detail = await _supplierPayments.GetSupplierPayableDetailAsync(supplierId);
        if (detail == null) return NotFound();

        return SwapView("_RecordPaymentModal", detail);
    }

    [HttpPost]
    public async Task<IActionResult> RecordPayment([FromForm] RecordSupplierPaymentDto dto)
    {
        try
        {
            await _supplierPayments.RecordPaymentAsync(dto);

            HttpContext.Items["supplierId"] = dto.SupplierId;
            return SwapResponse()
                .WithSuccessToast("Payment recorded")
                .WithTrigger(SupplierPaymentEvents.Supplierpayment.Changed, new { supplierId = dto.SupplierId })
                .Build();
        }
        catch (Exception ex)
        {
            return SwapResponse().WithErrorToast(ex.Message).Build();
        }
    }
}
