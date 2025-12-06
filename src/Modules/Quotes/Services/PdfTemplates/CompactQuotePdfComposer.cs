using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.Quotes.Services.PdfTemplates;

/// <summary>
/// Compact template composer - dense layout with minimal spacing.
/// Optimized for fitting more content on fewer pages.
/// </summary>
public class CompactQuotePdfComposer : QuotePdfComposerBase
{
    public override string TemplateLayout => "compact";
    
    public override void Compose(IDocumentContainer container, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(15, Unit.Millimetre);
            page.MarginBottom(20, Unit.Millimetre);
            page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Segoe UI"));
            
            // Compact Header
            page.Header().Element(c => ComposeCompactHeader(c, model, primaryColor));
            
            // Content
            page.Content().Element(c => ComposeContent(c, model, primaryColor));
            
            // Footer
            page.Footer().Element(c => ComposeStandardFooter(c, model));
        });
    }
    
    private void ComposeCompactHeader(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.PaddingBottom(10)
            .BorderBottom(2).BorderColor(Color.FromHex(primaryColor))
            .Row(row =>
            {
                // Left: Agency
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text(model.AgencyName)
                        .FontSize(18).Bold().FontColor(Color.FromHex(primaryColor));
                });
                
                // Right: Quote Info
                row.RelativeItem().Column(col =>
                {
                    col.Item().AlignRight().Text(model.ReferenceNumber)
                        .FontSize(12).FontColor(Color.FromHex(primaryColor)).SemiBold();
                    col.Item().AlignRight().Text($"Date: {model.CreatedAt:dd MMM yyyy}")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);
                    if (model.ValidUntil.HasValue)
                    {
                        col.Item().AlignRight().Text($"Valid: {model.ValidUntil.Value:dd MMM yyyy}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    }
                });
            });
    }
    
    private void ComposeContent(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.PaddingTop(10).Column(col =>
        {
            // Client Info (compact)
            col.Item().PaddingBottom(10)
                .Background(Colors.Grey.Lighten4)
                .Padding(8)
                .Row(row =>
                {
                    row.AutoItem().Text("Client: ").FontSize(10);
                    row.AutoItem().Text(model.ClientName ?? "Guest").Bold().FontSize(10);
                    if (!string.IsNullOrEmpty(model.ClientEmail))
                    {
                        row.AutoItem().PaddingLeft(15).Text(model.ClientEmail)
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    }
                    if (!string.IsNullOrEmpty(model.ClientPhone))
                    {
                        row.AutoItem().PaddingLeft(15).Text($"Tel: {model.ClientPhone}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    }
                });
            
            // Inventory Items
            foreach (var group in model.InventoryGroups)
            {
                foreach (var item in group.Items)
                {
                    col.Item().PaddingBottom(8)
                        .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                        .Element(c => ComposeCompactItem(c, item, model, primaryColor));
                }
            }
            
            // Quote Notes (compact)
            if (!string.IsNullOrEmpty(model.Notes))
            {
                col.Item().PaddingTop(10)
                    .Background(Colors.Green.Lighten5)
                    .Padding(8)
                    .Text($"Notes: {model.Notes}")
                    .FontSize(9);
            }
            
            // Rate Info
            col.Item().Element(c => ComposeRateInfo(c, model));
        });
    }
    
    private void ComposeCompactItem(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
    {
        container.Padding(5).Column(col =>
        {
            // Item Header Row
            col.Item().Row(row =>
            {
                // Name + Stars + Destination
                row.RelativeItem().Row(infoRow =>
                {
                    infoRow.AutoItem().Text(item.Name).FontSize(13).SemiBold();
                    
                    if (item.Rating.HasValue)
                    {
                        infoRow.AutoItem().PaddingLeft(5).Text(item.StarsDisplay)
                            .FontSize(10).FontColor(Colors.Amber.Darken1);
                    }
                    
                    if (!string.IsNullOrEmpty(item.Destination))
                    {
                        infoRow.AutoItem().PaddingLeft(8).Text($"• {item.Destination}")
                            .FontSize(10).FontColor(Colors.Grey.Darken1);
                    }
                    
                    if (model.ShowMealPlan && !string.IsNullOrEmpty(item.MealPlanCode))
                    {
                        infoRow.AutoItem().PaddingLeft(8)
                            .Background(Colors.Green.Lighten4)
                            .Padding(2).PaddingHorizontal(5)
                            .Text(item.MealPlanCode)
                            .FontSize(9).FontColor(Colors.Green.Darken3);
                    }
                });
            });
            
            // Rates in compact format
            col.Item().PaddingTop(3).Row(ratesRow =>
            {
                if (item.Type == InventoryType.Hotel)
                {
                    // Show first few rates inline
                    var displayRates = item.Seasons
                        .SelectMany(s => s.Rates.Select(r => new { Season = s.Name, Rate = r }))
                        .Take(6)
                        .ToList();
                    
                    foreach (var dr in displayRates)
                    {
                        ratesRow.AutoItem().PaddingRight(8)
                            .Background(Colors.Grey.Lighten3)
                            .Padding(2).PaddingHorizontal(5)
                            .Text($"{dr.Season}/{dr.Rate.RoomTypeCode}: {model.FormatPrice(dr.Rate.SellingPrice)}")
                            .FontSize(9);
                    }
                    
                    if (item.Seasons.SelectMany(s => s.Rates).Count() > 6)
                    {
                        ratesRow.AutoItem().Text("...")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    }
                }
                else
                {
                    // Non-hotel rates
                    var displayRates = item.Categories
                        .SelectMany(c => c.SeasonRates.Where(sr => sr.SellingPrice > 0)
                            .Select(sr => new { Category = c.Name, Season = sr.SeasonName, Price = sr.SellingPrice }))
                        .Take(6)
                        .ToList();
                    
                    foreach (var dr in displayRates)
                    {
                        ratesRow.AutoItem().PaddingRight(8)
                            .Background(Colors.Grey.Lighten3)
                            .Padding(2).PaddingHorizontal(5)
                            .Text($"{dr.Category}: {model.FormatPrice(dr.Price)}")
                            .FontSize(9);
                    }
                }
            });
            
            // Custom notes (if any)
            if (!string.IsNullOrEmpty(item.ItemNotes))
            {
                col.Item().PaddingTop(3)
                    .Background(Color.FromHex("#EDE9FE"))
                    .Padding(4)
                    .Text(item.ItemNotes)
                    .FontSize(8).FontColor(Color.FromHex("#5B21B6"));
            }
        });
    }
}
