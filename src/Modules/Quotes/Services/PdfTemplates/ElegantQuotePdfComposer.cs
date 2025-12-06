using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.Quotes.Services.PdfTemplates;

/// <summary>
/// Elegant template composer - refined design with serif fonts,
/// centered layout, decorative borders, and classic typography.
/// </summary>
public class ElegantQuotePdfComposer : QuotePdfComposerBase
{
    public override string TemplateLayout => "elegant";
    
    public override void Compose(IDocumentContainer container, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(25, Unit.Millimetre);
            page.MarginLeft(20, Unit.Millimetre);
            page.MarginRight(20, Unit.Millimetre);
            page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Georgia"));
            
            // Header
            page.Header().Element(c => ComposeElegantHeader(c, model, primaryColor));
            
            // Content
            page.Content().Element(c => ComposeContent(c, model, primaryColor));
            
            // Footer
            page.Footer().Element(c => ComposeElegantFooter(c, model));
        });
    }
    
    private void ComposeElegantHeader(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.PaddingBottom(30)
            .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
            .Column(col =>
            {
                // Centered Agency Name
                col.Item().AlignCenter().Text(model.AgencyName)
                    .FontSize(32).LetterSpacing(4f).FontColor(Colors.Grey.Darken3);
                
                if (!string.IsNullOrEmpty(model.AgencyAddress))
                {
                    col.Item().PaddingTop(8).AlignCenter().Text(model.AgencyAddress)
                        .FontSize(11).FontColor(Colors.Grey.Medium).LetterSpacing(2f);
                }
                
                // Decorative Divider
                col.Item().PaddingTop(20).AlignCenter()
                    .Width(60).Height(2).Background(Color.FromHex(primaryColor));
                
                // Quote Title
                col.Item().PaddingTop(20).AlignCenter().Text("QUOTATION")
                    .FontSize(10).FontColor(Colors.Grey.Medium).LetterSpacing(3f);
                
                col.Item().PaddingTop(8).AlignCenter().Text(model.ReferenceNumber)
                    .FontSize(24).LetterSpacing(1f);
            });
    }
    
    private void ComposeContent(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.Column(col =>
        {
            // Client & Date Section
            col.Item().PaddingTop(25).Element(c => ComposeInfoSection(c, model, primaryColor));
            
            // Properties
            col.Item().PaddingTop(35).Element(c => ComposeProperties(c, model, primaryColor));
            
            // Notes
            if (!string.IsNullOrEmpty(model.Notes))
            {
                col.Item().PaddingTop(35).Element(c => ComposeNotesSection(c, model, primaryColor));
            }
            
            // Rate Info
            col.Item().Element(c => ComposeRateInfo(c, model));
        });
    }
    
    private void ComposeInfoSection(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.BorderTop(1).BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
            .PaddingVertical(25)
            .Row(row =>
            {
                // Client
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("PREPARED FOR")
                        .FontSize(9).FontColor(Colors.Grey.Medium).LetterSpacing(2f);
                    col.Item().PaddingTop(5).Text(model.ClientName ?? "Guest")
                        .FontSize(14);
                    
                    if (!string.IsNullOrEmpty(model.ClientEmail))
                    {
                        col.Item().PaddingTop(2).Text(model.ClientEmail)
                            .FontSize(10).FontColor(Colors.Grey.Darken1);
                    }
                    
                    if (!string.IsNullOrEmpty(model.ClientPhone))
                    {
                        col.Item().Text(model.ClientPhone)
                            .FontSize(10).FontColor(Colors.Grey.Darken1);
                    }
                });
                
                // Date & Validity
                row.RelativeItem().Column(col =>
                {
                    col.Item().AlignRight().Text("DATE")
                        .FontSize(9).FontColor(Colors.Grey.Medium).LetterSpacing(2f);
                    col.Item().PaddingTop(5).AlignRight().Text(model.CreatedAt.ToString("dd MMMM yyyy"))
                        .FontSize(14);
                    
                    if (model.ValidUntil.HasValue)
                    {
                        col.Item().PaddingTop(10).AlignRight().Text("VALID UNTIL")
                            .FontSize(9).FontColor(Colors.Grey.Medium).LetterSpacing(2f);
                        col.Item().PaddingTop(5).AlignRight().Text(model.ValidUntil.Value.ToString("dd MMMM yyyy"))
                            .FontSize(14);
                    }
                });
            });
    }
    
    private void ComposeProperties(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.Column(col =>
        {
            foreach (var group in model.InventoryGroups)
            {
                foreach (var item in group.Items)
                {
                    col.Item().PaddingBottom(40)
                        .Element(c => ComposePropertySection(c, item, model, primaryColor));
                }
            }
        });
    }
    
    private void ComposePropertySection(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
    {
        container.Column(col =>
        {
            // Property Header
            col.Item().PaddingBottom(15).BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                .Row(row =>
                {
                    row.RelativeItem().Column(infoCol =>
                    {
                        // Name
                        infoCol.Item().Row(nameRow =>
                        {
                            nameRow.AutoItem().Text(item.Name)
                                .FontSize(18);
                            
                            if (item.Rating.HasValue)
                            {
                                nameRow.AutoItem().PaddingLeft(10).Text(item.StarsDisplay)
                                    .FontSize(13).FontColor(Color.FromHex(primaryColor)).LetterSpacing(3f);
                            }
                        });
                        
                        // Location
                        if (!string.IsNullOrEmpty(item.Destination))
                        {
                            infoCol.Item().PaddingTop(6).Text(item.Destination)
                                .FontSize(11).FontColor(Colors.Grey.Medium).Italic();
                        }
                        
                        // Meal Plan Badge
                        if (model.ShowMealPlan && !string.IsNullOrEmpty(item.MealPlan))
                        {
                            infoCol.Item().PaddingTop(8).Row(badgeRow =>
                            {
                                badgeRow.AutoItem()
                                    .Border(1).BorderColor(Color.FromHex(primaryColor))
                                    .Padding(5).PaddingHorizontal(14)
                                    .Text($"{item.MealPlanCode} - {item.MealPlan}")
                                    .FontSize(9).FontColor(Color.FromHex(primaryColor)).LetterSpacing(1f);
                            });
                        }
                    });
                });
            
            // Rate Table
            col.Item().PaddingTop(15).Element(c =>
            {
                if (item.Type == InventoryType.Hotel)
                    ComposeElegantHotelTable(c, item, model, primaryColor);
                else
                    ComposeElegantNonHotelTable(c, item, model, primaryColor);
            });
            
            // Notes
            if (!string.IsNullOrEmpty(item.Notes))
            {
                col.Item().PaddingTop(15)
                    .Background(Colors.Grey.Lighten4)
                    .BorderLeft(2).BorderColor(Colors.Grey.Lighten2)
                    .Padding(15)
                    .Text(item.Notes)
                    .FontSize(10).FontColor(Colors.Grey.Darken1).Italic();
            }
            
            // Custom Notes
            if (!string.IsNullOrEmpty(item.ItemNotes))
            {
                col.Item().PaddingTop(10)
                    .Background(Color.FromHex("#F5F3FF"))
                    .BorderLeft(2).BorderColor(Color.FromHex("#8B5CF6"))
                    .Padding(15)
                    .Text(item.ItemNotes)
                    .FontSize(10).FontColor(Color.FromHex("#5B21B6")).Italic();
            }
        });
    }
    
    private void ComposeElegantHotelTable(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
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
                header.Cell().Background(Colors.Grey.Lighten4)
                    .BorderBottom(2).BorderColor(Color.FromHex(primaryColor))
                    .Padding(14).Text("Season")
                    .FontSize(9).FontColor(Colors.Grey.Darken1).LetterSpacing(1.5f);
                    
                foreach (var roomType in item.RoomTypes)
                {
                    header.Cell().Background(Colors.Grey.Lighten4)
                        .BorderBottom(2).BorderColor(Color.FromHex(primaryColor))
                        .Padding(14).AlignCenter().Text(roomType.Code)
                        .FontSize(9).FontColor(Colors.Grey.Darken1).LetterSpacing(1.5f);
                }
            });
            
            // Data
            foreach (var season in item.Seasons)
            {
                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                    .Padding(14).Column(col =>
                    {
                        col.Item().Text(season.Name).FontSize(11);
                        col.Item().PaddingTop(3).Text(season.DateRange)
                            .FontSize(9).FontColor(Colors.Grey.Medium).Italic();
                    });
                
                foreach (var roomType in item.RoomTypes)
                {
                    var rate = season.Rates.FirstOrDefault(r => r.RoomTypeId == roomType.Id);
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                        .Padding(14).AlignCenter()
                        .Text(rate != null ? model.FormatPrice(rate.SellingPrice) : "—")
                        .FontSize(11)
                        .FontColor(rate != null ? Colors.Grey.Darken3 : Colors.Grey.Lighten1);
                }
            }
        });
    }
    
    private void ComposeElegantNonHotelTable(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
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
                header.Cell().Background(Colors.Grey.Lighten4)
                    .BorderBottom(2).BorderColor(Color.FromHex(primaryColor))
                    .Padding(14).Text("Category")
                    .FontSize(9).FontColor(Colors.Grey.Darken1).LetterSpacing(1.5f);
                    
                foreach (var season in item.Seasons)
                {
                    header.Cell().Background(Colors.Grey.Lighten4)
                        .BorderBottom(2).BorderColor(Color.FromHex(primaryColor))
                        .Padding(14).AlignCenter().Text(season.Name)
                        .FontSize(9).FontColor(Colors.Grey.Darken1).LetterSpacing(1.5f);
                }
            });
            
            // Data
            foreach (var category in item.Categories)
            {
                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                    .Padding(14).Column(col =>
                    {
                        col.Item().Text(category.Name).FontSize(11);
                        if (!string.IsNullOrEmpty(category.Description))
                        {
                            col.Item().PaddingTop(3).Text(category.Description)
                                .FontSize(9).FontColor(Colors.Grey.Medium).Italic();
                        }
                    });
                
                foreach (var seasonRate in category.SeasonRates)
                {
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                        .Padding(14).AlignCenter()
                        .Text(seasonRate.SellingPrice > 0 ? model.FormatPrice(seasonRate.SellingPrice) : "—")
                        .FontSize(11)
                        .FontColor(seasonRate.SellingPrice > 0 ? Colors.Grey.Darken3 : Colors.Grey.Lighten1);
                }
            }
        });
    }
    
    private void ComposeNotesSection(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.Border(1).BorderColor(Colors.Grey.Lighten2)
            .Padding(25)
            .Column(col =>
            {
                col.Item().Text("NOTES")
                    .FontSize(10).FontColor(Colors.Grey.Medium).LetterSpacing(2f);
                col.Item().PaddingTop(10).Text(model.Notes)
                    .FontSize(11).LineHeight(1.7f);
            });
    }
    
    private void ComposeElegantFooter(IContainer container, QuotePdfViewModel model)
    {
        if (!model.ShowFooter)
            return;
        
        container.Column(col =>
        {
            col.Item().AlignCenter().Text(text =>
            {
                text.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Grey.Medium));
                text.Span("— ");
                text.CurrentPageNumber();
                text.Span(" —");
            });
            
            if (!string.IsNullOrEmpty(model.AgencyFooterText))
            {
                col.Item().PaddingTop(5).AlignCenter()
                    .Text(model.AgencyFooterText)
                    .FontSize(8).FontColor(Colors.Grey.Medium);
            }
        });
    }
}
