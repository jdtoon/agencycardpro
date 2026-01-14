using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AgencyCardPro.Modules.Invoicing.Services.Pdf;

public class StandardInvoicePdfComposer : IInvoicePdfComposer
{
    public IDocument Compose(InvoicePdfViewModel model)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

                page.Header().Element(header => ComposeHeader(header, model));
                page.Content().Element(content => ComposeContent(content, model));
                page.Footer().Element(footer => ComposeFooter(footer, model));
            });
        });
    }

    private void ComposeHeader(IContainer container, InvoicePdfViewModel model)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text("INVOICE").FontSize(24).SemiBold().FontColor(Colors.Blue.Medium);
                column.Item().Text($"#{model.Invoice.InvoiceNumber}").FontSize(14).FontColor(Colors.Grey.Medium);
                column.Item().Text($"Issue Date: {model.Invoice.IssueDate:yyyy-MM-dd}");
                column.Item().Text($"Due Date: {model.Invoice.DueDate:yyyy-MM-dd}");
                
                if (model.Invoice.Status != Entities.InvoiceStatus.Issued)
                {
                     column.Item().Text(model.Invoice.Status.ToString().ToUpper()).FontSize(14).Bold().FontColor(Colors.Red.Medium);
                }
            });

            row.ConstantItem(150).Column(column =>
            {
                // Placeholder for logo if we had bytes, defaulting to text for now
                column.Item().AlignRight().Text(model.AgencyName).FontSize(14).SemiBold();
                foreach(var line in model.AgencyAddress.Split('\n'))
                {
                    column.Item().AlignRight().Text(line.Trim());
                }
            });
        });
    }

    private void ComposeContent(IContainer container, InvoicePdfViewModel model)
    {
        container.PaddingVertical(40).Column(column =>
        {
            // Bill To
            column.Item().Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Bill To:").Bold();
                    col.Item().Text(model.ClientName);
                    foreach(var line in model.ClientAddress.Split('\n'))
                    {
                        col.Item().Text(line.Trim());
                    }
                });
            });

            column.Item().PaddingVertical(20).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

            // Table
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3); // Description
                    columns.RelativeColumn();  // Qty
                    columns.RelativeColumn();  // Unit Price
                    columns.RelativeColumn();  // Total
                });

                table.Header(header =>
                {
                    header.Cell().Text("Description").Bold();
                    header.Cell().AlignRight().Text("Qty").Bold();
                    header.Cell().AlignRight().Text("Unit Price").Bold();
                    header.Cell().AlignRight().Text("Total").Bold();
                    
                    header.Cell().ColumnSpan(4).PaddingTop(5).LineHorizontal(1).LineColor(Colors.Black);
                });

                foreach (var line in model.Invoice.Lines)
                {
                    table.Cell().PaddingVertical(5).Text(line.Description);
                    table.Cell().PaddingVertical(5).AlignRight().Text($"{line.Quantity}");
                    table.Cell().PaddingVertical(5).AlignRight().Text($"{line.UnitPrice:N2}");
                    table.Cell().PaddingVertical(5).AlignRight().Text($"{line.LineTotal:N2}");
                }
                
                // Totals
                table.Footer(footer =>
                {
                    footer.Cell().ColumnSpan(4).PaddingTop(10).LineHorizontal(1).LineColor(Colors.Black);
                });
            });

            // Summary
            column.Item().PaddingTop(10).AlignRight().Column(col => 
            {
                col.Item().Row(row => {
                    row.RelativeItem().AlignRight().Text("Subtotal:").SemiBold();
                    row.ConstantItem(100).AlignRight().Text($"{model.Invoice.Subtotal:N2} {model.Invoice.CurrencyCode}");
                });
                
                if (model.Invoice.TaxAmount > 0)
                {
                    col.Item().Row(row => {
                        row.RelativeItem().AlignRight().Text("Tax:").SemiBold();
                        row.ConstantItem(100).AlignRight().Text($"{model.Invoice.TaxAmount:N2} {model.Invoice.CurrencyCode}");
                    });
                }

                col.Item().PaddingTop(5).Row(row => {
                    row.RelativeItem().AlignRight().Text("Total:").Bold().FontSize(12);
                    row.ConstantItem(100).AlignRight().Text($"{model.Invoice.Total:N2} {model.Invoice.CurrencyCode}").Bold().FontSize(12);
                });
            });

            if (!string.IsNullOrWhiteSpace(model.Invoice.Notes))
            {
                column.Item().PaddingTop(25).Column(col => 
                {
                    col.Item().Text("Notes:").Bold();
                    col.Item().Text(model.Invoice.Notes);
                });
            }
        });
    }

    private void ComposeFooter(IContainer container, InvoicePdfViewModel model)
    {
        container.Column(column =>
        {
            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
            column.Item().PaddingTop(5).AlignCenter().Text(x =>
            {
                x.Span("Thank you for your business!").FontSize(10).FontColor(Colors.Grey.Darken2);
            });
        });
    }
}
