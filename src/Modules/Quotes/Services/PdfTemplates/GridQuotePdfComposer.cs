using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Inventory.Entities;

namespace AgencyCardPro.Modules.Quotes.Services.PdfTemplates;

/// <summary>
/// Grid template composer - the default template.
/// Features season/room type grid tables with professional styling.
/// </summary>
public class GridQuotePdfComposer : QuotePdfComposerBase
{
    public override string TemplateLayout => "grid";
    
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
                foreach (var item in group.Items)
                {
                    col.Item()
                        .PaddingBottom(25)
                        .Element(c => ComposeInventoryItem(c, item, model, primaryColor));
                }
            }
            
            // Quote Notes
            col.Item().Element(c => ComposeQuoteNotes(c, model));
            
            // Rate Info
            col.Item().Element(c => ComposeRateInfo(c, model));
        });
    }
    
    private void ComposeInventoryItem(IContainer container, QuoteItemDto item, QuotePdfViewModel model, string primaryColor)
    {
        container.Column(col =>
        {
            // Item Header (name, stars, destination, meal plan)
            col.Item().PaddingBottom(12).Element(c => ComposeItemHeader(c, item, model));
            
            // Rate Table
            if (item.Type == InventoryType.Hotel)
            {
                col.Item().Element(c => ComposeHotelRateTable(c, item, model));
            }
            else
            {
                col.Item().Element(c => ComposeNonHotelRateTable(c, item, model));
            }
            
            // Notes
            col.Item().Element(c => ComposeItemNotes(c, item, model));
        });
    }
}
