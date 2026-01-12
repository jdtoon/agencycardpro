using AgencyCardPro.Modules.Bookings.Entities;
using AgencyCardPro.Modules.Branding.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AgencyCardPro.Modules.Bookings.Services;

public interface IBookingVoucherPdfService
{
    byte[] Generate(Booking booking, BookingItem item, AgencySettings agency);
}

public class BookingVoucherPdfService : IBookingVoucherPdfService
{
    public BookingVoucherPdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generate(Booking booking, BookingItem item, AgencySettings agency)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text(agency.AgencyName).SemiBold().FontSize(16);
                        if (!string.IsNullOrWhiteSpace(agency.Email) || !string.IsNullOrWhiteSpace(agency.Phone))
                        {
                            col.Item().Text($"{agency.Email} {agency.Phone}".Trim()).FontSize(10).FontColor(Colors.Grey.Darken2);
                        }
                    });

                    row.ConstantItem(220).AlignRight().Column(col =>
                    {
                        col.Item().Text("SERVICE VOUCHER").SemiBold().FontSize(14);
                        col.Item().Text($"Voucher No: {item.VoucherNumber}").FontSize(10).FontColor(Colors.Grey.Darken2);
                        col.Item().Text($"Our Ref: {booking.BookingRef}").FontSize(10).FontColor(Colors.Grey.Darken2);
                    });
                });

                page.Content().Column(col =>
                {
                    col.Spacing(14);

                    col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item().Text("TO").SemiBold();
                            left.Item().Text(item.Supplier?.Name ?? "Supplier");
                            if (!string.IsNullOrWhiteSpace(item.Supplier?.ContactEmail))
                                left.Item().Text(item.Supplier!.ContactEmail).FontSize(10).FontColor(Colors.Grey.Darken2);
                            if (!string.IsNullOrWhiteSpace(item.Supplier?.ContactPhone))
                                left.Item().Text(item.Supplier!.ContactPhone).FontSize(10).FontColor(Colors.Grey.Darken2);
                        });

                        row.RelativeItem().Column(right =>
                        {
                            right.Item().Text("GUEST DETAILS").SemiBold();
                            right.Item().Text($"Lead Guest: {booking.LeadGuestName ?? "(not set)"}");
                            if (!string.IsNullOrWhiteSpace(booking.LeadGuestNationality))
                                right.Item().Text($"Nationality: {booking.LeadGuestNationality}");
                            right.Item().Text($"Total Guests: {booking.Pax}");
                        });
                    });

                    col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                    col.Item().Text("SERVICE DETAILS").SemiBold();

                    var dateText = item.EndDate.HasValue
                        ? $"{item.ServiceDate:dd MMM yyyy} → {item.EndDate:dd MMM yyyy}"
                        : $"{item.ServiceDate:dd MMM yyyy}";

                    col.Item().Text($"Service: {item.ServiceType} - {item.ServiceName}");
                    col.Item().Text($"Dates: {dateText}");
                    if (item.Nights.HasValue)
                        col.Item().Text($"Nights: {item.Nights.Value}");
                    if (item.Quantity > 1)
                        col.Item().Text($"Quantity: {item.Quantity}");

                    if (!string.IsNullOrWhiteSpace(item.SupplierReference))
                        col.Item().Text($"Supplier Ref: {item.SupplierReference}");

                    col.Item().Text($"Payment: Direct billing to {agency.AgencyName}").FontColor(Colors.Grey.Darken2);

                    if (!string.IsNullOrWhiteSpace(booking.SpecialRequests))
                    {
                        col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        col.Item().Text("SPECIAL REQUESTS").SemiBold();
                        col.Item().Text(booking.SpecialRequests);
                    }
                });

                page.Footer().AlignCenter().Text(agency.PdfFooterText ?? "").FontSize(9).FontColor(Colors.Grey.Darken2);
            });
        });

        return document.GeneratePdf();
    }
}
