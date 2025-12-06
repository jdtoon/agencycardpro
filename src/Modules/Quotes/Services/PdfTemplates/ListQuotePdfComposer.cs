using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.Quotes.Services.PdfTemplates;

/// <summary>
/// List template composer - simple vertical list layout.
/// Good for quotes with many items but fewer rate variations.
/// </summary>
public class ListQuotePdfComposer : QuotePdfComposerBase
{
    public override string TemplateLayout => "list";
    
    public override void Compose(IDocumentContainer container, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(15, Unit.Millimetre);
            page.MarginBottom(20, Unit.Millimetre);
            page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Segoe UI"));
            
            // Header
            page.Header().Element(c => ComposeHeader(c, model, primaryColor));
            
            // Content
            page.Content().Element(c => ComposeContent(c, model, primaryColor));
            
            // Footer
            page.Footer().Element(c => ComposeStandardFooter(c, model));
        });
    }
    
    private void ComposeHeader(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.PaddingBottom(15)
            .BorderBottom(3).BorderColor(Color.FromHex(primaryColor))
            .Element(c => ComposeStandardHeader(c, model));
    }
    
    private void ComposeContent(IContainer container, QuotePdfViewModel model, string primaryColor)
    {
        container.PaddingTop(20).Column(col =>
        {
            // Inventory Groups
            foreach (var group in model.InventoryGroups)
            {
                // Group Header
                col.Item().PaddingBottom(10)
                    .Background(Color.FromHex(primaryColor))
                    .Padding(10)
                    .Row(row =>
                    {
                        row.AutoItem().Text(group.TypeIcon).FontSize(16);
                        row.AutoItem().PaddingLeft(8).Text(group.TypeName)
                            .FontColor(Colors.White).Bold().FontSize(14);
                    });
                
                foreach (var item in group.Items)
                {
                    col.Item().PaddingBottom(15)
                        .Element(c => ComposeListItem(c, item, model, primaryColor));
                }
            }
            
            // Quote Notes
            col.Item().Element(c => ComposeQuoteNotes(c, model));
            
            // Rate Info
            col.Item().Element(c => ComposeRateInfo(c, model));
        });
    }
    
    private void ComposeListItem(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
    {
        container.Border(1).BorderColor(Colors.Grey.Lighten2)
            .Column(col =>
            {
                // Item Header
                col.Item().Background(Colors.Grey.Lighten4)
                    .Padding(10)
                    .Row(row =>
                    {
                        row.RelativeItem().Column(infoCol =>
                        {
                            // Name + Stars
                            infoCol.Item().Row(nameRow =>
                            {
                                nameRow.AutoItem().Text(item.Name).FontSize(14).Bold();
                                if (item.Rating.HasValue)
                                {
                                    nameRow.AutoItem().PaddingLeft(8).Text(item.StarsDisplay)
                                        .FontSize(11).FontColor(Colors.Amber.Darken1);
                                }
                            });
                            
                            // Destination
                            if (!string.IsNullOrEmpty(item.Destination))
                            {
                                infoCol.Item().Text(item.Destination)
                                    .FontSize(10).FontColor(Colors.Grey.Darken1);
                            }
                        });
                        
                        // Meal Plan Badge
                        if (model.ShowMealPlan && !string.IsNullOrEmpty(item.MealPlan))
                        {
                            row.AutoItem().AlignMiddle()
                                .Background(Colors.Green.Lighten4)
                                .Padding(4).PaddingHorizontal(8)
                                .Text($"{item.MealPlanCode}")
                                .FontSize(10).FontColor(Colors.Green.Darken3);
                        }
                    });
                
                // Rates as inline badges
                col.Item().Padding(10).Column(ratesCol =>
                {
                    if (item.Type == InventoryType.Hotel)
                    {
                        foreach (var season in item.Seasons)
                        {
                            ratesCol.Item().PaddingBottom(5).Row(seasonRow =>
                            {
                                seasonRow.ConstantItem(120).Text(season.Name)
                                    .FontSize(10).Bold();
                                seasonRow.ConstantItem(100).Text(season.DateRange)
                                    .FontSize(9).FontColor(Colors.Grey.Darken1);
                                
                                foreach (var roomType in item.RoomTypes)
                                {
                                    var rate = season.Rates.FirstOrDefault(r => r.RoomTypeId == roomType.Id);
                                    seasonRow.AutoItem().PaddingLeft(8)
                                        .Background(rate != null ? Colors.Grey.Lighten3 : Colors.White)
                                        .Padding(3).PaddingHorizontal(6)
                                        .Text($"{roomType.Code}: {(rate != null ? model.FormatPrice(rate.SellingPrice) : "-")}")
                                        .FontSize(9);
                                }
                            });
                        }
                    }
                    else
                    {
                        foreach (var category in item.Categories)
                        {
                            ratesCol.Item().PaddingBottom(5).Row(catRow =>
                            {
                                catRow.ConstantItem(150).Text(category.Name)
                                    .FontSize(10).Bold();
                                
                                foreach (var seasonRate in category.SeasonRates)
                                {
                                    catRow.AutoItem().PaddingLeft(8)
                                        .Background(seasonRate.SellingPrice > 0 ? Colors.Grey.Lighten3 : Colors.White)
                                        .Padding(3).PaddingHorizontal(6)
                                        .Text($"{seasonRate.SeasonName}: {(seasonRate.SellingPrice > 0 ? model.FormatPrice(seasonRate.SellingPrice) : "-")}")
                                        .FontSize(9);
                                }
                            });
                        }
                    }
                });
                
                // Notes
                if (!string.IsNullOrEmpty(item.Notes) || !string.IsNullOrEmpty(item.ItemNotes))
                {
                    col.Item().BorderTop(1).BorderColor(Colors.Grey.Lighten2)
                        .Padding(10)
                        .Element(c => ComposeItemNotes(c, item, model));
                }
            });
    }
}
