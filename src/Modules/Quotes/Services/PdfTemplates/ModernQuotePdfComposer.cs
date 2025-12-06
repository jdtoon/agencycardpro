using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.Quotes.Services.PdfTemplates;

/// <summary>
/// Modern template composer - contemporary design with hero header, 
/// gradient backgrounds, rounded corners, and badge styling.
/// </summary>
public class ModernQuotePdfComposer : QuotePdfComposerBase
{
    public override string TemplateLayout => "modern";
    
    public override void Compose(IDocumentContainer container, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(10, Unit.Millimetre);
            page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Segoe UI"));
            
            // No header - hero header is part of content
            
            // Content
            page.Content().Element(c => ComposeContent(c, model, primaryColor));
            
            // Footer
            page.Footer().Element(c => ComposeStandardFooter(c, model));
        });
    }
    
    private void ComposeContent(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.Column(col =>
        {
            // Hero Header
            col.Item().Element(c => ComposeHeroHeader(c, model, primaryColor));
            
            // Client Strip
            col.Item().PaddingTop(20).Element(c => ComposeClientStrip(c, model, primaryColor));
            
            // Property Cards
            col.Item().PaddingTop(15).Element(c => ComposePropertyCards(c, model, primaryColor));
            
            // Notes Card
            if (!string.IsNullOrEmpty(model.Notes))
            {
                col.Item().PaddingTop(20).Element(c => ComposeNotesCard(c, model, primaryColor));
            }
            
            // Rate Info
            col.Item().Element(c => ComposeRateInfo(c, model));
        });
    }
    
    private void ComposeHeroHeader(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.Background(Color.FromHex(primaryColor))
            .Padding(25)
            .Row(row =>
            {
                // Left: Agency
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text(model.AgencyName)
                        .FontSize(26).Bold().FontColor(Colors.White);
                    
                    if (!string.IsNullOrEmpty(model.AgencyAddress))
                    {
                        col.Item().PaddingTop(4).Text(model.AgencyAddress)
                            .FontSize(11).FontColor(Colors.White.WithAlpha(217));
                    }
                });
                
                // Right: Quote Info
                row.RelativeItem().Column(col =>
                {
                    col.Item().AlignRight().Text("QUOTE")
                        .FontSize(11).FontColor(Colors.White.WithAlpha(204)).LetterSpacing(2f);
                    col.Item().AlignRight().Text(model.ReferenceNumber)
                        .FontSize(24).Bold().FontColor(Colors.White);
                    col.Item().AlignRight().Text(model.CreatedAt.ToString("dd MMMM yyyy"))
                        .FontSize(11).FontColor(Colors.White.WithAlpha(217));
                });
            });
    }
    
    private void ComposeClientStrip(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.Background(Colors.White)
            .Border(1).BorderColor(Colors.Grey.Lighten2)
            .Padding(16)
            .Row(row =>
            {
                // Client Info
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("PREPARED FOR")
                        .FontSize(9).FontColor(Colors.Grey.Darken1).LetterSpacing(1f);
                    col.Item().Text(model.ClientName ?? "Guest")
                        .FontSize(18).Bold();
                    
                    if (!string.IsNullOrEmpty(model.ClientEmail))
                    {
                        col.Item().Text(model.ClientEmail)
                            .FontSize(10).FontColor(Colors.Grey.Darken1);
                    }
                });
                
                // Valid Until
                if (model.ValidUntil.HasValue)
                {
                    row.ConstantItem(150).Column(col =>
                    {
                        col.Item().AlignRight().Text("VALID UNTIL")
                            .FontSize(9).FontColor(Colors.Grey.Darken1).LetterSpacing(1f);
                        col.Item().AlignRight().Text(model.ValidUntil.Value.ToString("dd MMM yyyy"))
                            .FontSize(14).SemiBold().FontColor(Color.FromHex(primaryColor));
                    });
                }
            });
    }
    
    private void ComposePropertyCards(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.Column(col =>
        {
            foreach (var group in model.InventoryGroups)
            {
                foreach (var item in group.Items)
                {
                    col.Item().PaddingBottom(16)
                        .Element(c => ComposePropertyCard(c, item, model, primaryColor));
                }
            }
        });
    }
    
    private void ComposePropertyCard(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
    {
        container.Background(Colors.White)
            .Border(1).BorderColor(Colors.Grey.Lighten2)
            .Column(col =>
            {
                // Card Header
                col.Item().Background(Colors.Grey.Lighten4)
                    .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                    .Padding(16)
                    .Row(row =>
                    {
                        // Property Icon/Image placeholder
                        row.ConstantItem(90).Height(70)
                            .Background(Color.FromHex(primaryColor))
                            .AlignCenter().AlignMiddle()
                            .Text(item.Type switch
                            {
                                InventoryType.Hotel => "🏨",
                                InventoryType.Flight => "✈️",
                                InventoryType.Excursion => "🎯",
                                InventoryType.Transfer => "🚐",
                                _ => "📦"
                            }).FontSize(28).FontColor(Colors.White);
                        
                        // Property Details
                        row.RelativeItem().PaddingLeft(16).Column(detailsCol =>
                        {
                            // Name + Stars
                            detailsCol.Item().Row(nameRow =>
                            {
                                nameRow.AutoItem().Text(item.Name)
                                    .FontSize(16).Bold();
                                if (item.Rating.HasValue)
                                {
                                    nameRow.AutoItem().PaddingLeft(6).Text(item.StarsDisplay)
                                        .FontSize(12).FontColor(Colors.Amber.Darken1);
                                }
                            });
                            
                            // Location
                            if (!string.IsNullOrEmpty(item.Destination))
                            {
                                detailsCol.Item().Text($"📍 {item.Destination}")
                                    .FontSize(11).FontColor(Colors.Grey.Darken1);
                            }
                            
                            // Badges
                            detailsCol.Item().PaddingTop(8).Row(badgeRow =>
                            {
                                if (model.ShowMealPlan && !string.IsNullOrEmpty(item.MealPlan))
                                {
                                    badgeRow.AutoItem().PaddingRight(8)
                                        .Background(Colors.Green.Lighten4)
                                        .Padding(4).PaddingHorizontal(10)
                                        .Text($"{item.MealPlanCode} - {item.MealPlan}")
                                        .FontSize(9).FontColor(Colors.Green.Darken3).SemiBold();
                                }
                                
                                badgeRow.AutoItem()
                                    .Background(Color.FromHex(primaryColor).WithAlpha(38))
                                    .Padding(4).PaddingHorizontal(10)
                                    .Text(item.Type.ToString())
                                    .FontSize(9).FontColor(Color.FromHex(primaryColor)).SemiBold();
                            });
                        });
                    });
                
                // Rate Grid
                col.Item().Element(c => 
                {
                    if (item.Type == InventoryType.Hotel)
                        ComposeModernHotelRateTable(c, item, model, primaryColor);
                    else
                        ComposeModernNonHotelRateTable(c, item, model, primaryColor);
                });
                
                // Notes
                if (!string.IsNullOrEmpty(item.Notes))
                {
                    col.Item().Background(Colors.Amber.Lighten5)
                        .BorderTop(1).BorderColor(Colors.Amber.Lighten3)
                        .Padding(12)
                        .Row(row =>
                        {
                            row.AutoItem().Text("💡").FontSize(10);
                            row.RelativeItem().PaddingLeft(8).Text(item.Notes)
                                .FontSize(10).FontColor(Colors.Amber.Darken3);
                        });
                }
                
                // Custom Notes
                if (!string.IsNullOrEmpty(item.ItemNotes))
                {
                    col.Item().Background(Color.FromHex("#F5F3FF"))
                        .BorderTop(1).BorderColor(Color.FromHex("#C4B5FD"))
                        .Padding(12)
                        .Row(row =>
                        {
                            row.AutoItem().Text("📝").FontSize(10);
                            row.RelativeItem().PaddingLeft(8).Text(item.ItemNotes)
                                .FontSize(10).FontColor(Color.FromHex("#5B21B6"));
                        });
                }
            });
    }
    
    private void ComposeModernHotelRateTable(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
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
                header.Cell().Background(Color.FromHex(primaryColor))
                    .Padding(12).Text("Season")
                    .FontColor(Colors.White).SemiBold().FontSize(10);
                    
                foreach (var roomType in item.RoomTypes)
                {
                    header.Cell().Background(Color.FromHex(primaryColor))
                        .Padding(12).AlignCenter().Text(roomType.Code)
                        .FontColor(Colors.White).SemiBold().FontSize(10);
                }
            });
            
            // Data
            foreach (var season in item.Seasons)
            {
                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                    .Padding(12).Column(col =>
                    {
                        col.Item().Text(season.Name).SemiBold().FontSize(11);
                        col.Item().Text(season.DateRange).FontSize(9).FontColor(Colors.Grey.Medium);
                    });
                
                foreach (var roomType in item.RoomTypes)
                {
                    var rate = season.Rates.FirstOrDefault(r => r.RoomTypeId == roomType.Id);
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                        .Padding(12).AlignCenter()
                        .Text(rate != null ? model.FormatPrice(rate.SellingPrice) : "-")
                        .FontSize(12).Bold()
                        .FontColor(rate != null ? Color.FromHex(primaryColor) : Colors.Grey.Lighten1);
                }
            }
        });
    }
    
    private void ComposeModernNonHotelRateTable(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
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
                header.Cell().Background(Color.FromHex(primaryColor))
                    .Padding(12).Text("Category")
                    .FontColor(Colors.White).SemiBold().FontSize(10);
                    
                foreach (var season in item.Seasons)
                {
                    header.Cell().Background(Color.FromHex(primaryColor))
                        .Padding(12).AlignCenter().Text(season.Name)
                        .FontColor(Colors.White).SemiBold().FontSize(10);
                }
            });
            
            // Data
            foreach (var category in item.Categories)
            {
                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                    .Padding(12).Column(col =>
                    {
                        col.Item().Text(category.Name).SemiBold().FontSize(11);
                        if (!string.IsNullOrEmpty(category.Description))
                        {
                            col.Item().Text(category.Description).FontSize(9).FontColor(Colors.Grey.Medium);
                        }
                    });
                
                foreach (var seasonRate in category.SeasonRates)
                {
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3)
                        .Padding(12).AlignCenter()
                        .Text(seasonRate.SellingPrice > 0 ? model.FormatPrice(seasonRate.SellingPrice) : "-")
                        .FontSize(12).Bold()
                        .FontColor(seasonRate.SellingPrice > 0 ? Color.FromHex(primaryColor) : Colors.Grey.Lighten1);
                }
            }
        });
    }
    
    private void ComposeNotesCard(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.Background(Color.FromHex(primaryColor).WithAlpha(20))
            .Border(1).BorderColor(Color.FromHex(primaryColor).WithAlpha(51))
            .Padding(16)
            .Column(col =>
            {
                col.Item().Text("NOTES")
                    .FontSize(11).Bold().FontColor(Color.FromHex(primaryColor)).LetterSpacing(1f);
                col.Item().PaddingTop(6).Text(model.Notes)
                    .FontSize(10).LineHeight(1.6f);
            });
    }
}
