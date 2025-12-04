# QuestPDF Migration Guide

> **Purpose:** Replace PuppeteerSharp with QuestPDF for 10x better PDF generation performance
> **Impact:** Enables 15-20 clients per server instead of 3-4
> **Effort:** 2-3 days
> **Risk:** Medium (PDF templates must be completely rewritten)

---

## Why Migrate?

### Current State: PuppeteerSharp

| Metric | Value |
|--------|-------|
| Memory per PDF | 200-400MB (Chrome instance) |
| PDF generation time | 1-3 seconds |
| Startup overhead | 2-5 seconds (Chrome launch) |
| Max concurrent PDFs (1GB container) | 2-3 |
| Docker image size impact | +400MB (Chromium) |

### Target State: QuestPDF

| Metric | Value |
|--------|-------|
| Memory per PDF | 5-20MB |
| PDF generation time | 50-200ms |
| Startup overhead | ~50ms |
| Max concurrent PDFs (1GB container) | 15-20 |
| Docker image size impact | +5MB |

### Business Impact

```
Current: 8GB server → 5-6 clients max
After:   8GB server → 25-30 clients
         
Revenue per server: 5x improvement
```

---

## Migration Steps

### Phase 1: Add QuestPDF Package

```bash
cd src
dotnet add package QuestPDF
```

**Note:** QuestPDF is MIT licensed and free for commercial use.

### Phase 2: Create QuestPDF Service

Create `src/Modules/Quotes/Services/QuestPdfService.cs`:

```csharp
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgencyCardPro.Modules.Quotes.Services;

namespace AgencyCardPro.Modules.Quotes.Services;

public interface IQuestPdfService
{
    byte[] GenerateQuotePdf(QuotePdfViewModel model);
}

public class QuestPdfService : IQuestPdfService
{
    public QuestPdfService()
    {
        // Configure QuestPDF license (Community = free)
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateQuotePdf(QuotePdfViewModel model)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(c => ComposeHeader(c, model));
                page.Content().Element(c => ComposeContent(c, model));
                page.Footer().Element(c => ComposeFooter(c, model));
            });
        });

        return document.GeneratePdf();
    }

    private void ComposeHeader(IContainer container, QuotePdfViewModel model)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text(model.AgencyName)
                    .FontSize(20)
                    .Bold()
                    .FontColor(Color.FromHex(model.PrimaryColor));
                
                col.Item().Text($"Quote: {model.ReferenceNumber}")
                    .FontSize(12);
                
                col.Item().Text($"Date: {model.QuoteDate:MMMM d, yyyy}")
                    .FontSize(10)
                    .FontColor(Colors.Grey.Medium);
            });

            if (!string.IsNullOrEmpty(model.LogoBase64))
            {
                row.ConstantItem(100).Image(
                    Convert.FromBase64String(model.LogoBase64.Split(',').Last()));
            }
        });
    }

    private void ComposeContent(IContainer container, QuotePdfViewModel model)
    {
        container.Column(col =>
        {
            // Client Info
            col.Item().PaddingVertical(10).Element(c => ComposeClientInfo(c, model));

            // Rate Cards
            foreach (var group in model.RateCardGroups)
            {
                col.Item().PaddingTop(15).Element(c => ComposeRateCardGroup(c, group, model));
            }

            // Totals
            if (model.ShowTotals)
            {
                col.Item().PaddingTop(20).Element(c => ComposeTotals(c, model));
            }
        });
    }

    private void ComposeClientInfo(IContainer container, QuotePdfViewModel model)
    {
        container.Background(Colors.Grey.Lighten4)
            .Padding(15)
            .Column(col =>
            {
                col.Item().Text("Prepared For").Bold().FontSize(12);
                col.Item().Text(model.ClientName ?? "Guest");
                
                if (!string.IsNullOrEmpty(model.ClientEmail))
                    col.Item().Text(model.ClientEmail).FontColor(Colors.Grey.Darken1);
                
                if (!string.IsNullOrEmpty(model.ClientPhone))
                    col.Item().Text(model.ClientPhone).FontColor(Colors.Grey.Darken1);
            });
    }

    private void ComposeRateCardGroup(IContainer container, RateCardGroupViewModel group, QuotePdfViewModel model)
    {
        container.Column(col =>
        {
            // Group Header
            col.Item()
                .Background(Color.FromHex(model.PrimaryColor))
                .Padding(8)
                .Text(group.GroupName)
                .FontColor(Colors.White)
                .Bold();

            // Rate Cards Table
            col.Item().Table(table =>
            {
                // Define columns
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3); // Name
                    columns.RelativeColumn(2); // Season/Category
                    columns.RelativeColumn(1); // Price
                });

                // Header row
                table.Header(header =>
                {
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Item").Bold();
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Details").Bold();
                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).AlignRight().Text("Price").Bold();
                });

                // Data rows
                foreach (var item in group.Items)
                {
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.Name);
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(item.SeasonOrCategory);
                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight()
                        .Text($"{model.OutputCurrencySymbol}{item.FinalPrice:N2}");
                }
            });
        });
    }

    private void ComposeTotals(IContainer container, QuotePdfViewModel model)
    {
        container.AlignRight().Width(200).Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Text("Subtotal:").Bold();
                row.ConstantItem(80).AlignRight().Text($"{model.OutputCurrencySymbol}{model.Subtotal:N2}");
            });

            if (model.TotalMarkup > 0)
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Text("Markup:");
                    row.ConstantItem(80).AlignRight().Text($"{model.OutputCurrencySymbol}{model.TotalMarkup:N2}");
                });
            }

            col.Item().PaddingTop(5).BorderTop(2).BorderColor(Color.FromHex(model.PrimaryColor)).Row(row =>
            {
                row.RelativeItem().Text("TOTAL:").Bold().FontSize(14);
                row.ConstantItem(80).AlignRight().Text($"{model.OutputCurrencySymbol}{model.GrandTotal:N2}")
                    .Bold().FontSize(14);
            });
        });
    }

    private void ComposeFooter(IContainer container, QuotePdfViewModel model)
    {
        container.Column(col =>
        {
            col.Item().AlignCenter().Text(text =>
            {
                text.Span("Page ");
                text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });

            if (!string.IsNullOrEmpty(model.FooterText))
            {
                col.Item().AlignCenter().Text(model.FooterText)
                    .FontSize(8)
                    .FontColor(Colors.Grey.Medium);
            }
        });
    }
}
```

### Phase 3: Register Service

Update `src/Modules/Quotes/QuotesModule.cs`:

```csharp
// Add to RegisterServices method:
services.AddSingleton<IQuestPdfService, QuestPdfService>();
```

### Phase 4: Update QuoteController

Modify `src/Modules/Quotes/Controllers/QuoteController.cs`:

```csharp
// Add dependency injection
private readonly IQuestPdfService _questPdfService;

// In constructor:
public QuoteController(..., IQuestPdfService questPdfService)
{
    _questPdfService = questPdfService;
    // ...
}

// Replace PuppeteerSharp PDF generation:
[HttpPost]
public async Task<IActionResult> DownloadPdf([FromForm] QuoteConfigDto config)
{
    var model = await _quoteService.BuildPreviewViewModelAsync(config);
    
    // OLD: PuppeteerSharp
    // var pdfBytes = await _pdfGenerator.GeneratePdfAsync(htmlContent);
    
    // NEW: QuestPDF
    var pdfBytes = _questPdfService.GenerateQuotePdf(model);
    
    return File(pdfBytes, "application/pdf", $"Quote-{model.ReferenceNumber}.pdf");
}
```

### Phase 5: Remove PuppeteerSharp

1. **Remove package:**
```bash
dotnet remove package PuppeteerSharp
```

2. **Delete old service:**
- Remove `PuppeteerPdfService.cs` (or similar)

3. **Update Dockerfile** (if Chrome was installed):
```dockerfile
# Remove these lines:
# RUN apt-get update && apt-get install -y chromium
# ENV PUPPETEER_EXECUTABLE_PATH=/usr/bin/chromium
```

### Phase 6: Update All PDF Templates

The existing 6 templates need to be recreated in QuestPDF:

| Template | Approach |
|----------|----------|
| Grid | Use `Table` with grid layout |
| List | Use `Column` with items |
| Compact | Minimal spacing, smaller fonts |
| Modern | Use accent colors, clean lines |
| Elegant | Add decorative borders, serif fonts |
| Executive | Formal layout, conservative styling |

Create separate composer classes for each:

```
src/Modules/Quotes/Services/PdfTemplates/
├── GridTemplateComposer.cs
├── ListTemplateComposer.cs
├── CompactTemplateComposer.cs
├── ModernTemplateComposer.cs
├── ElegantTemplateComposer.cs
└── ExecutiveTemplateComposer.cs
```

Each implements:

```csharp
public interface IQuotePdfTemplateComposer
{
    void Compose(IDocumentContainer container, QuotePdfViewModel model);
}
```

### Phase 7: Update Custom Template System

The Quote Template Builder (Sprint 14) renders to HTML. Options:

**Option A: Keep HTML for Custom Templates**
- Use PuppeteerSharp ONLY for custom templates
- Built-in templates use QuestPDF
- Gradual migration

**Option B: Convert Template Builder to QuestPDF**
- Template definition generates QuestPDF code
- More complex but fully consistent
- Best long-term solution

**Recommendation:** Option A for initial migration, Option B later.

---

## Testing Checklist

- [ ] Generate PDF with each built-in template
- [ ] Verify all fields render correctly
- [ ] Test with agency logo
- [ ] Test without agency logo
- [ ] Test multi-page quotes (10+ rate cards)
- [ ] Test currency symbols (€, £, R, $)
- [ ] Test special characters in names
- [ ] Test empty/null fields
- [ ] Load test: 20 concurrent PDF generations
- [ ] Memory profiling: verify <50MB per PDF

---

## Rollback Plan

If issues discovered post-migration:

1. Keep PuppeteerSharp code in separate branch
2. Add feature flag: `FeatureFlags:UseQuestPdf`
3. Toggle between implementations:

```csharp
if (_featureFlags.UseQuestPdf)
    return _questPdfService.GenerateQuotePdf(model);
else
    return await _puppeteerService.GeneratePdfAsync(html);
```

---

## Performance Validation

After migration, verify:

```bash
# Memory during PDF generation
docker stats agencycardpro_app

# Expected: ~120MB during PDF vs ~500MB with Puppeteer
```

```bash
# PDF generation time
# Add timing logs or use Application Insights

# Expected: <200ms vs 1-3s with Puppeteer
```

---

## Resources

- [QuestPDF Documentation](https://www.questpdf.com/documentation/getting-started.html)
- [QuestPDF GitHub](https://github.com/QuestPDF/QuestPDF)
- [QuestPDF Fluent API Reference](https://www.questpdf.com/api-reference/index.html)
- [QuestPDF Previewer](https://www.questpdf.com/documentation/document-previewer.html) - Hot reload during development
