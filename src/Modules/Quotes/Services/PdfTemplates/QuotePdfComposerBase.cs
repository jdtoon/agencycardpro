using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Quotes.Services;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.Quotes.Services.PdfTemplates;

/// <summary>
/// Base class for QuestPDF template composers.
/// Provides shared components: header, footer, client info, rate tables.
/// </summary>
public abstract class QuotePdfComposerBase : IQuotePdfComposer
{
    /// <inheritdoc />
    public abstract string TemplateLayout { get; }
    
    /// <inheritdoc />
    public abstract void Compose(IDocumentContainer container, QuotePdfViewModel model);
    
    // ===== SHARED COLORS =====
    
    protected static string ParseColor(string hexColor)
    {
        // QuestPDF expects hex without # or with #
        return hexColor.StartsWith("#") ? hexColor : $"#{hexColor}";
    }
    
    // ===== SHARED: STANDARD HEADER =====
    
    /// <summary>
    /// Composes a standard two-column header with agency info on left, quote info on right.
    /// </summary>
    protected void ComposeStandardHeader(IContainer container, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        container.Row(row =>
        {
            // Left: Agency Info
            row.RelativeItem().Column(col =>
            {
                if (!string.IsNullOrEmpty(model.AgencyLogoUrl))
                {
                    // For URL-based logos, we'd need to fetch the image
                    // For now, show agency name as fallback
                    col.Item().Text(model.AgencyName)
                        .FontSize(24).Bold()
                        .FontColor(primaryColor);
                }
                else
                {
                    col.Item().Text(model.AgencyName)
                        .FontSize(24).Bold()
                        .FontColor(primaryColor);
                }
                
                if (!string.IsNullOrEmpty(model.AgencyAddress))
                {
                    col.Item().Text(model.AgencyAddress)
                        .FontSize(10).FontColor(Colors.Grey.Darken1);
                }
                
                if (!string.IsNullOrEmpty(model.AgencyPhone))
                {
                    col.Item().Text($"Tel: {model.AgencyPhone}")
                        .FontSize(10).FontColor(Colors.Grey.Darken1);
                }
                
                if (!string.IsNullOrEmpty(model.AgencyEmail))
                {
                    col.Item().Text(model.AgencyEmail)
                        .FontSize(10).FontColor(Colors.Grey.Darken1);
                }
            });
            
            // Right: Quote Info
            row.RelativeItem().Column(col =>
            {
                col.Item().AlignRight().Text("RATE QUOTE")
                    .FontSize(20).Bold();
                    
                col.Item().AlignRight().Text(model.ReferenceNumber)
                    .FontSize(14).FontColor(primaryColor).SemiBold();
                    
                col.Item().AlignRight().Text($"Date: {model.CreatedAt:dd MMMM yyyy}")
                    .FontSize(10).FontColor(Colors.Grey.Darken1);
                    
                if (model.ValidUntil.HasValue)
                {
                    col.Item().AlignRight().Text($"Valid Until: {model.ValidUntil.Value:dd MMM yyyy}")
                        .FontSize(10).FontColor(Colors.Grey.Darken1);
                }
                
                col.Item().PaddingTop(10).AlignRight().Column(clientCol =>
                {
                    clientCol.Item().Text("Prepared for:").FontSize(10);
                    clientCol.Item().Text(model.ClientName ?? "Guest")
                        .FontSize(14).Bold();
                        
                    if (!string.IsNullOrEmpty(model.ClientEmail))
                    {
                        clientCol.Item().Text(model.ClientEmail)
                            .FontSize(11).FontColor(Colors.Grey.Darken1);
                    }
                    
                    if (!string.IsNullOrEmpty(model.ClientPhone))
                    {
                        clientCol.Item().Text($"Tel: {model.ClientPhone}")
                            .FontSize(11).FontColor(Colors.Grey.Darken1);
                    }
                });
            });
        });
    }
    
    // ===== SHARED: HOTEL RATE TABLE =====
    
    /// <summary>
    /// Composes a hotel rate table with seasons as rows and room types as columns.
    /// </summary>
    protected void ComposeHotelRateTable(IContainer container, QuoteItemDto item, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        if (!item.Seasons.Any() || !item.RoomTypes.Any())
            return;
        
        container.Table(table =>
        {
            // Define columns: Season + one per room type
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(3); // Season/Dates column
                foreach (var _ in item.RoomTypes)
                {
                    columns.RelativeColumn(2); // Room type columns
                }
            });
            
            // Header row
            table.Header(header =>
            {
                header.Cell().Background(Colors.Grey.Darken3)
                    .Padding(8).Text("Season / Dates")
                    .FontColor(Colors.White).Bold().FontSize(10);
                    
                foreach (var roomType in item.RoomTypes)
                {
                    header.Cell().Background(Colors.Grey.Darken3)
                        .Padding(8).AlignCenter().Text(roomType.Code)
                        .FontColor(Colors.White).Bold().FontSize(10);
                }
            });
            
            // Data rows
            foreach (var season in item.Seasons)
            {
                // Season cell
                table.Cell()
                    .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                    .Padding(8)
                    .Column(col =>
                    {
                        col.Item().Text(season.Name).Bold().FontSize(11);
                        col.Item().Text(season.DateRange).FontSize(9).FontColor(Colors.Grey.Darken1);
                    });
                
                // Rate cells
                foreach (var roomType in item.RoomTypes)
                {
                    var rate = season.Rates.FirstOrDefault(r => r.RoomTypeId == roomType.Id);
                    
                    table.Cell()
                        .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                        .Padding(8).AlignCenter()
                        .Text(rate != null ? model.FormatPrice(rate.SellingPrice) : "-")
                        .FontSize(10)
                        .FontColor(rate != null ? Colors.Grey.Darken3 : Colors.Grey.Lighten1);
                }
            }
        });
    }
    
    // ===== SHARED: NON-HOTEL RATE TABLE =====
    
    /// <summary>
    /// Composes a non-hotel rate table with categories as rows and seasons as columns.
    /// </summary>
    protected void ComposeNonHotelRateTable(IContainer container, QuoteItemDto item, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        if (!item.Seasons.Any() || !item.Categories.Any())
            return;
        
        container.Table(table =>
        {
            // Define columns: Category + one per season
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(3); // Category column
                foreach (var _ in item.Seasons)
                {
                    columns.RelativeColumn(2); // Season columns
                }
            });
            
            // Header row
            table.Header(header =>
            {
                header.Cell().Background(Colors.Grey.Darken3)
                    .Padding(8).Text("Category")
                    .FontColor(Colors.White).Bold().FontSize(10);
                    
                foreach (var season in item.Seasons)
                {
                    header.Cell().Background(Colors.Grey.Darken3)
                        .Padding(8).AlignCenter().Text(season.Name)
                        .FontColor(Colors.White).Bold().FontSize(10);
                }
            });
            
            // Data rows
            foreach (var category in item.Categories)
            {
                // Category cell
                table.Cell()
                    .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                    .Padding(8)
                    .Column(col =>
                    {
                        col.Item().Text(category.Name).Bold().FontSize(11);
                        if (!string.IsNullOrEmpty(category.Description))
                        {
                            col.Item().Text(category.Description).FontSize(9).FontColor(Colors.Grey.Darken1);
                        }
                    });
                
                // Rate cells per season
                foreach (var seasonRate in category.SeasonRates)
                {
                    table.Cell()
                        .BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                        .Padding(8).AlignCenter()
                        .Text(seasonRate.SellingPrice > 0 ? model.FormatPrice(seasonRate.SellingPrice) : "-")
                        .FontSize(10)
                        .FontColor(seasonRate.SellingPrice > 0 ? Colors.Grey.Darken3 : Colors.Grey.Lighten1);
                }
            }
        });
    }
    
    // ===== SHARED: ITEM HEADER =====
    
    /// <summary>
    /// Composes an item header with optional image, name, stars, destination, meal plan.
    /// </summary>
    protected void ComposeItemHeader(IContainer container, QuoteItemDto item, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        container.Row(row =>
        {
            // Image (if enabled and available)
            if (model.ShowImages && !string.IsNullOrEmpty(item.ImageUrl))
            {
                row.ConstantItem(100).Height(70)
                    .Background(Colors.Grey.Lighten3)
                    .AlignCenter().AlignMiddle()
                    .Text("🏨").FontSize(24); // Placeholder - actual image loading would need HTTP fetch
            }
            
            // Info
            row.RelativeItem().PaddingLeft(model.ShowImages && !string.IsNullOrEmpty(item.ImageUrl) ? 15 : 0)
                .Column(col =>
                {
                    // Name + Stars
                    col.Item().Row(nameRow =>
                    {
                        nameRow.AutoItem().Text(item.Name).FontSize(16).Bold();
                        
                        if (item.Rating.HasValue)
                        {
                            nameRow.AutoItem().PaddingLeft(8).Text(item.StarsDisplay)
                                .FontSize(11).FontColor(Colors.Amber.Darken1);
                        }
                    });
                    
                    // Destination
                    if (!string.IsNullOrEmpty(item.Destination))
                    {
                        col.Item().Text(item.Destination)
                            .FontSize(11).FontColor(Colors.Grey.Darken1);
                    }
                    
                    // Meal Plan Badge
                    if (model.ShowMealPlan && !string.IsNullOrEmpty(item.MealPlan))
                    {
                        col.Item().PaddingTop(5).Row(badgeRow =>
                        {
                            badgeRow.AutoItem()
                                .Background(Colors.Green.Lighten4)
                                .Padding(3).PaddingHorizontal(8)
                                .Text($"{item.MealPlanCode} - {item.MealPlan}")
                                .FontSize(10).FontColor(Colors.Green.Darken3);
                        });
                    }
                });
        });
    }
    
    // ===== SHARED: NOTES =====
    
    /// <summary>
    /// Composes item notes section.
    /// </summary>
    protected void ComposeItemNotes(IContainer container, QuoteItemDto item, QuotePdfViewModel model)
    {
        if (!string.IsNullOrEmpty(item.Notes))
        {
            container.PaddingTop(8)
                .Background(Colors.Grey.Lighten4)
                .Padding(8)
                .Text(item.Notes)
                .FontSize(10).FontColor(Colors.Grey.Darken1);
        }
        
        // Per-item custom notes (Sprint 4 feature)
        if (!string.IsNullOrEmpty(item.ItemNotes))
        {
            container.PaddingTop(8)
                .Background(Color.FromHex("#EDE9FE"))
                .BorderLeft(3).BorderColor(Color.FromHex("#8B5CF6"))
                .Padding(8)
                .Text(item.ItemNotes)
                .FontSize(10).FontColor(Color.FromHex("#5B21B6"));
        }
    }
    
    // ===== SHARED: QUOTE NOTES =====
    
    /// <summary>
    /// Composes the quote-level notes section.
    /// </summary>
    protected void ComposeQuoteNotes(IContainer container, QuotePdfViewModel model)
    {
        var primaryColor = ParseColor(model.PrimaryColor);
        
        if (!string.IsNullOrEmpty(model.Notes))
        {
            container.PaddingTop(20)
                .Background(Colors.Green.Lighten5)
                .BorderLeft(3).BorderColor(Color.FromHex(primaryColor))
                .Padding(12)
                .Column(col =>
                {
                    col.Item().Text("Notes:").Bold().FontSize(11).FontColor(Colors.Green.Darken3);
                    col.Item().Text(model.Notes).FontSize(10);
                });
        }
    }
    
    // ===== SHARED: RATE INFO =====
    
    /// <summary>
    /// Composes the rate information disclaimer.
    /// </summary>
    protected void ComposeRateInfo(IContainer container, QuotePdfViewModel model)
    {
        container.PaddingTop(15)
            .BorderTop(1).BorderColor(Colors.Grey.Lighten2)
            .PaddingTop(10)
            .Text($"* All rates per room/person per night in {model.CurrencyCode}. Service fee of {model.MarkupPercentage}% included. Rates subject to availability at time of booking.")
            .FontSize(9).FontColor(Colors.Grey.Medium);
    }
    
    // ===== SHARED: STANDARD FOOTER =====
    
    /// <summary>
    /// Composes a standard footer with terms, page numbers, and contact info.
    /// </summary>
    protected void ComposeStandardFooter(IContainer container, QuotePdfViewModel model)
    {
        if (!model.ShowFooter)
            return;
        
        container.Column(col =>
        {
            col.Item().AlignCenter().Text(text =>
            {
                text.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Grey.Medium));
                text.Span("Page ");
                text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });
            
            if (!string.IsNullOrEmpty(model.AgencyFooterText))
            {
                col.Item().PaddingTop(5).AlignCenter()
                    .Text(model.AgencyFooterText)
                    .FontSize(8).FontColor(Colors.Grey.Medium);
            }
            
            if (!string.IsNullOrEmpty(model.AgencyWebsite))
            {
                col.Item().AlignCenter()
                    .Text(model.AgencyWebsite)
                    .FontSize(8).FontColor(Colors.Grey.Medium);
            }
        });
    }
}
