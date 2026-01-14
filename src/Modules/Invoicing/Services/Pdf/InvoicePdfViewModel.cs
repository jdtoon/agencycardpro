using AgencyCardPro.Modules.Invoicing.Entities;

namespace AgencyCardPro.Modules.Invoicing.Services.Pdf;

public record InvoicePdfViewModel(
    Invoice Invoice,
    string ClientName,
    string ClientAddress,
    string AgencyName,
    string AgencyAddress,
    string AgencyLogoPath
);
