using QuestPDF.Infrastructure;

namespace AgencyCardPro.Modules.Invoicing.Services.Pdf;

public interface IInvoicePdfComposer
{
    IDocument Compose(InvoicePdfViewModel model);
}
