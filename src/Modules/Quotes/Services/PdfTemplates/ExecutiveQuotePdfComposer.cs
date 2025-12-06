using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.Quotes.Services.PdfTemplates;

/// <summary>
/// Executive template composer - formal, conservative design
/// suitable for corporate clients. Clean lines, professional spacing.
/// </summary>
public class ExecutiveQuotePdfComposer : QuotePdfComposerBase
{
    public override string TemplateLayout => "executive";
    
    public override void Compose(IDocumentContainer container, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(20, Unit.Millimetre);
            page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));
            
            // Header
            page.Header().Element(c => ComposeExecutiveHeader(c, model, primaryColor));
            
            // Content
            page.Content().Element(c => ComposeContent(c, model, primaryColor));
            
            // Footer
            page.Footer().Element(c => ComposeExecutiveFooter(c, model, primaryColor));
        });
    }
    
    private void ComposeExecutiveHeader(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.Column(col =>
        {
            // Top Bar with Agency
            col.Item().Row(row =>
            {
                row.RelativeItem().Column(agencyCol =>
                {
                    agencyCol.Item().Text(model.AgencyName)
                        .FontSize(22).Bold().FontColor(Colors.Grey.Darken3);
                    
                    if (!string.IsNullOrEmpty(model.AgencyAddress))
                    {
                        agencyCol.Item().Text(model.AgencyAddress)
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    }
                    
                    agencyCol.Item().Row(contactRow =>
                    {
                        if (!string.IsNullOrEmpty(model.AgencyPhone))
                        {
                            contactRow.AutoItem().Text($"T: {model.AgencyPhone}")
                                .FontSize(9).FontColor(Colors.Grey.Darken1);
                        }
                        if (!string.IsNullOrEmpty(model.AgencyEmail))
                        {
                            contactRow.AutoItem().PaddingLeft(15).Text($"E: {model.AgencyEmail}")
                                .FontSize(9).FontColor(Colors.Grey.Darken1);
                        }
                    });
                });
                
                // Quote Box
                row.ConstantItem(150)
                    .Border(2).BorderColor(Color.FromHex(primaryColor))
                    .Padding(12)
                    .Column(quoteCol =>
                    {
                        quoteCol.Item().Text("QUOTATION")
                            .FontSize(9).Bold().FontColor(Color.FromHex(primaryColor));
                        quoteCol.Item().PaddingTop(4).Text(model.ReferenceNumber)
                            .FontSize(14).Bold();
                        quoteCol.Item().PaddingTop(4).Text(model.CreatedAt.ToString("dd/MM/yyyy"))
                            .FontSize(9);
                    });
            });
            
            // Divider
            col.Item().PaddingTop(15).Height(2).Background(Color.FromHex(primaryColor));
            
            // Client Info Bar
            col.Item().PaddingTop(15)
                .Background(Colors.Grey.Lighten4)
                .Padding(12)
                .Row(row =>
                {
                    row.RelativeItem().Column(clientCol =>
                    {
                        clientCol.Item().Text("TO:")
                            .FontSize(8).Bold().FontColor(Colors.Grey.Darken1);
                        clientCol.Item().Text(model.ClientName ?? "Guest")
                            .FontSize(11).Bold();
                        if (!string.IsNullOrEmpty(model.ClientEmail))
                        {
                            clientCol.Item().Text(model.ClientEmail).FontSize(9);
                        }
                        if (!string.IsNullOrEmpty(model.ClientPhone))
                        {
                            clientCol.Item().Text(model.ClientPhone).FontSize(9);
                        }
                    });
                    
                    if (model.ValidUntil.HasValue)
                    {
                        row.ConstantItem(120).Column(validCol =>
                        {
                            validCol.Item().AlignRight().Text("VALID UNTIL:")
                                .FontSize(8).Bold().FontColor(Colors.Grey.Darken1);
                            validCol.Item().AlignRight().Text(model.ValidUntil.Value.ToString("dd/MM/yyyy"))
                                .FontSize(11).Bold().FontColor(Color.FromHex(primaryColor));
                        });
                    }
                });
        });
    }
    
    private void ComposeContent(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.PaddingTop(20).Column(col =>
        {
            // Section Header
            col.Item().PaddingBottom(10)
                .Background(Colors.Grey.Darken3)
                .Padding(8)
                .Text("SERVICES & RATES")
                .FontSize(10).Bold().FontColor(Colors.White);
            
            // Properties
            foreach (var group in model.InventoryGroups)
            {
                foreach (var item in group.Items)
                {
                    col.Item().PaddingBottom(20)
                        .Element(c => ComposeExecutiveItem(c, item, model, primaryColor));
                }
            }
            
            // Notes Section
            if (!string.IsNullOrEmpty(model.Notes))
            {
                col.Item().PaddingTop(10)
                    .BorderTop(1).BorderColor(Colors.Grey.Lighten2)
                    .PaddingTop(10)
                    .Column(notesCol =>
                    {
                        notesCol.Item().Text("NOTES & CONDITIONS")
                            .FontSize(9).Bold().FontColor(Colors.Grey.Darken2);
                        notesCol.Item().PaddingTop(5).Text(model.Notes)
                            .FontSize(9).LineHeight(1.5f);
                    });
            }
            
            // Rate Info
            col.Item().Element(c => ComposeRateInfo(c, model));
        });
    }
    
    private void ComposeExecutiveItem(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
    {
        container.Column(col =>
        {
            // Item Header
            col.Item().BorderBottom(1).BorderColor(Color.FromHex(primaryColor))
                .PaddingBottom(8)
                .Row(row =>
                {
                    row.RelativeItem().Row(nameRow =>
                    {
                        nameRow.AutoItem().Text(item.Name)
                            .FontSize(13).Bold();
                        
                        if (item.Rating.HasValue)
                        {
                            nameRow.AutoItem().PaddingLeft(8).Text(item.StarsDisplay)
                                .FontSize(11).FontColor(Colors.Amber.Darken1);
                        }
                        
                        if (!string.IsNullOrEmpty(item.Destination))
                        {
                            nameRow.AutoItem().PaddingLeft(10).Text($"| {item.Destination}")
                                .FontSize(10).FontColor(Colors.Grey.Darken1);
                        }
                    });
                    
                    // Type & Meal
                    row.AutoItem().Row(tagsRow =>
                    {
                        tagsRow.AutoItem()
                            .Background(Colors.Grey.Darken3)
                            .Padding(3).PaddingHorizontal(8)
                            .Text(item.Type.ToString())
                            .FontSize(8).FontColor(Colors.White);
                        
                        if (model.ShowMealPlan && !string.IsNullOrEmpty(item.MealPlanCode))
                        {
                            tagsRow.AutoItem().PaddingLeft(5)
                                .Background(Colors.Green.Darken2)
                                .Padding(3).PaddingHorizontal(8)
                                .Text(item.MealPlanCode)
                                .FontSize(8).FontColor(Colors.White);
                        }
                    });
                });
            
            // Rate Table
            col.Item().PaddingTop(10).Element(c =>
            {
                if (item.Type == InventoryType.Hotel)
                    ComposeExecutiveHotelTable(c, item, model, primaryColor);
                else
                    ComposeExecutiveNonHotelTable(c, item, model, primaryColor);
            });
            
            // Notes
            if (!string.IsNullOrEmpty(item.Notes))
            {
                col.Item().PaddingTop(8)
                    .Background(Colors.Grey.Lighten4)
                    .Padding(8)
                    .Text($"Note: {item.Notes}")
                    .FontSize(9).FontColor(Colors.Grey.Darken1);
            }
            
            // Custom Notes
            if (!string.IsNullOrEmpty(item.ItemNotes))
            {
                col.Item().PaddingTop(5)
                    .Background(Color.FromHex("#EDE9FE"))
                    .BorderLeft(3).BorderColor(Color.FromHex("#8B5CF6"))
                    .Padding(8)
                    .Text(item.ItemNotes)
                    .FontSize(9).FontColor(Color.FromHex("#5B21B6"));
            }
        });
    }
    
    private void ComposeExecutiveHotelTable(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
    {
        if (!item.Seasons.Any() || !item.RoomTypes.Any())
            return;
        
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(3);
                foreach (var _ in item.RoomTypes)
                {
                    columns.RelativeColumn(2);
                }
            });
            
            // Header
            table.Header(header =>
            {
                header.Cell().Background(Colors.Grey.Darken2)
                    .Padding(8).Text("SEASON / PERIOD")
                    .FontSize(8).Bold().FontColor(Colors.White);
                    
                foreach (var roomType in item.RoomTypes)
                {
                    header.Cell().Background(Colors.Grey.Darken2)
                        .Padding(8).AlignCenter().Text(roomType.Code)
                        .FontSize(8).Bold().FontColor(Colors.White);
                }
            });
            
            // Data rows with alternating colors
            var isAlt = false;
            foreach (var season in item.Seasons)
            {
                var bgColor = isAlt ? Colors.Grey.Lighten4 : Colors.White;
                
                table.Cell().Background(bgColor)
                    .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                    .Padding(8).Column(col =>
                    {
                        col.Item().Text(season.Name).FontSize(10).SemiBold();
                        col.Item().Text(season.DateRange).FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                
                foreach (var roomType in item.RoomTypes)
                {
                    var rate = season.Rates.FirstOrDefault(r => r.RoomTypeId == roomType.Id);
                    table.Cell().Background(bgColor)
                        .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                        .Padding(8).AlignCenter()
                        .Text(rate != null ? model.FormatPrice(rate.SellingPrice) : "N/A")
                        .FontSize(10).SemiBold()
                        .FontColor(rate != null ? Colors.Grey.Darken3 : Colors.Grey.Lighten1);
                }
                
                isAlt = !isAlt;
            }
        });
    }
    
    private void ComposeExecutiveNonHotelTable(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
    {
        if (!item.Seasons.Any() || !item.Categories.Any())
            return;
        
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(3);
                foreach (var _ in item.Seasons)
                {
                    columns.RelativeColumn(2);
                }
            });
            
            // Header
            table.Header(header =>
            {
                header.Cell().Background(Colors.Grey.Darken2)
                    .Padding(8).Text("CATEGORY")
                    .FontSize(8).Bold().FontColor(Colors.White);
                    
                foreach (var season in item.Seasons)
                {
                    header.Cell().Background(Colors.Grey.Darken2)
                        .Padding(8).AlignCenter().Text(season.Name)
                        .FontSize(8).Bold().FontColor(Colors.White);
                }
            });
            
            // Data rows with alternating colors
            var isAlt = false;
            foreach (var category in item.Categories)
            {
                var bgColor = isAlt ? Colors.Grey.Lighten4 : Colors.White;
                
                table.Cell().Background(bgColor)
                    .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                    .Padding(8).Column(col =>
                    {
                        col.Item().Text(category.Name).FontSize(10).SemiBold();
                        if (!string.IsNullOrEmpty(category.Description))
                        {
                            col.Item().Text(category.Description).FontSize(8).FontColor(Colors.Grey.Darken1);
                        }
                    });
                
                foreach (var seasonRate in category.SeasonRates)
                {
                    table.Cell().Background(bgColor)
                        .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                        .Padding(8).AlignCenter()
                        .Text(seasonRate.SellingPrice > 0 ? model.FormatPrice(seasonRate.SellingPrice) : "N/A")
                        .FontSize(10).SemiBold()
                        .FontColor(seasonRate.SellingPrice > 0 ? Colors.Grey.Darken3 : Colors.Grey.Lighten1);
                }
                
                isAlt = !isAlt;
            }
        });
    }
    
    private void ComposeExecutiveFooter(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        if (!model.ShowFooter)
            return;
        
        container.Column(col =>
        {
            col.Item().BorderTop(2).BorderColor(Color.FromHex(primaryColor))
                .PaddingTop(8)
                .Row(row =>
                {
                    row.RelativeItem().Text(model.AgencyFooterText ?? "Terms & Conditions Apply")
                        .FontSize(8).FontColor(Colors.Grey.Darken1);
                    
                    row.AutoItem().Text(text =>
                    {
                        text.DefaultTextStyle(x => x.FontSize(8).FontColor(Colors.Grey.Darken1));
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                });
            
            if (!string.IsNullOrEmpty(model.AgencyWebsite))
            {
                col.Item().AlignCenter().Text(model.AgencyWebsite)
                    .FontSize(8).FontColor(Colors.Grey.Darken1);
            }
        });
    }
}
