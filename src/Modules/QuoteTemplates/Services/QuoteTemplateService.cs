using System.Text;
using System.Text.Json;
using AgencyCardPro.Data;
using AgencyCardPro.Modules.QuoteTemplates.Entities;
using AgencyCardPro.Modules.Quotes.Services;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Modules.QuoteTemplates.Services;

/// <summary>
/// Service interface for Quote PDF Template operations.
/// </summary>
public interface IQuoteTemplateService
{
    /// <summary>Gets all templates matching the filter.</summary>
    Task<List<QuoteTemplateListDto>> GetTemplatesAsync(QuoteTemplateFilterDto? filter = null);
    
    /// <summary>Gets paginated templates matching the filter.</summary>
    Task<PaginatedList<QuoteTemplateListDto>> GetTemplatesPaginatedAsync(QuoteTemplateFilterDto? filter, int page, int pageSize);
    
    /// <summary>Gets templates available for selection in Quote Builder (active only).</summary>
    Task<List<QuoteTemplateSelectDto>> GetTemplatesForSelectionAsync();
    
    /// <summary>Gets a single template by ID.</summary>
    Task<QuoteTemplateDetailDto?> GetTemplateByIdAsync(int id);
    
    /// <summary>Creates a new template.</summary>
    Task<QuotePdfTemplate> CreateTemplateAsync(QuoteTemplateCreateDto dto);
    
    /// <summary>Updates an existing template.</summary>
    Task<QuotePdfTemplate?> UpdateTemplateAsync(int id, QuoteTemplateCreateDto dto);
    
    /// <summary>Deletes a template (system templates cannot be deleted).</summary>
    Task<bool> DeleteTemplateAsync(int id);
    
    /// <summary>Duplicates a template.</summary>
    Task<QuotePdfTemplate?> DuplicateTemplateAsync(int id, string newName);
    
    /// <summary>Toggles template active status.</summary>
    Task<bool> ToggleActiveAsync(int id);
    
    /// <summary>Renders a template to HTML for PDF generation.</summary>
    Task<string> RenderTemplateAsync(int templateId, QuotePdfViewModel viewModel);
    
    /// <summary>Gets the default template definition for new templates.</summary>
    QuoteTemplateDefinition GetDefaultDefinition();
    
    /// <summary>Generates a thumbnail for a template (base64 PNG).</summary>
    Task<string?> GenerateThumbnailAsync(int templateId, QuotePdfViewModel sampleData);
}

/// <summary>
/// Service implementation for Quote PDF Template operations.
/// </summary>
public class QuoteTemplateService : IQuoteTemplateService
{
    private readonly AppDbContext _db;
    private readonly ILogger<QuoteTemplateService> _logger;
    
    // Legacy built-in templates that existed before the custom template system
    private static readonly List<QuoteTemplateSelectDto> LegacyTemplates = new()
    {
        new() { Id = -1, Name = "Grid (Default)", Description = "Matrix layout with room types as columns", IsLegacy = true, LegacyLayout = "grid" },
        new() { Id = -2, Name = "List", Description = "Vertical list with all details", IsLegacy = true, LegacyLayout = "list" },
        new() { Id = -3, Name = "Compact", Description = "Space-efficient minimal design", IsLegacy = true, LegacyLayout = "compact" },
        new() { Id = -4, Name = "Modern", Description = "Clean contemporary styling", IsLegacy = true, LegacyLayout = "modern" },
        new() { Id = -5, Name = "Elegant", Description = "Sophisticated premium look", IsLegacy = true, LegacyLayout = "elegant" },
        new() { Id = -6, Name = "Executive", Description = "Professional business style", IsLegacy = true, LegacyLayout = "executive" },
    };

    public QuoteTemplateService(AppDbContext db, ILogger<QuoteTemplateService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<List<QuoteTemplateListDto>> GetTemplatesAsync(QuoteTemplateFilterDto? filter = null)
    {
        var query = _db.QuotePdfTemplates.AsQueryable();
        
        if (filter?.IsActive.HasValue == true)
            query = query.Where(t => t.IsActive == filter.IsActive.Value);
            
        if (filter?.IsSystem.HasValue == true)
            query = query.Where(t => t.IsSystem == filter.IsSystem.Value);
            
        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(t => t.Name.Contains(filter.Search) || 
                                     (t.Description != null && t.Description.Contains(filter.Search)));
        
        return await query
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .Select(t => new QuoteTemplateListDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                IsSystem = t.IsSystem,
                IsActive = t.IsActive,
                ThumbnailBase64 = t.ThumbnailBase64,
                Icon = t.Icon,
                SortOrder = t.SortOrder,
                CreatedAt = t.CreatedAt,
                CreatedByName = t.CreatedBy != null ? t.CreatedBy.Email : null
            })
            .ToListAsync();
    }

    public async Task<PaginatedList<QuoteTemplateListDto>> GetTemplatesPaginatedAsync(QuoteTemplateFilterDto? filter, int page, int pageSize)
    {
        var query = _db.QuotePdfTemplates.AsQueryable();
        
        if (filter?.IsActive.HasValue == true)
            query = query.Where(t => t.IsActive == filter.IsActive.Value);
            
        if (filter?.IsSystem.HasValue == true)
            query = query.Where(t => t.IsSystem == filter.IsSystem.Value);
            
        if (!string.IsNullOrWhiteSpace(filter?.Search))
            query = query.Where(t => t.Name.Contains(filter.Search) || 
                                     (t.Description != null && t.Description.Contains(filter.Search)));
        
        var orderedQuery = query
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .Select(t => new QuoteTemplateListDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                IsSystem = t.IsSystem,
                IsActive = t.IsActive,
                ThumbnailBase64 = t.ThumbnailBase64,
                Icon = t.Icon,
                SortOrder = t.SortOrder,
                CreatedAt = t.CreatedAt,
                CreatedByName = t.CreatedBy != null ? t.CreatedBy.Email : null
            });
        
        return await PaginatedList<QuoteTemplateListDto>.CreateAsync(orderedQuery, page, pageSize);
    }

    public async Task<List<QuoteTemplateSelectDto>> GetTemplatesForSelectionAsync()
    {
        // Get custom templates that are active
        var customTemplates = await _db.QuotePdfTemplates
            .Where(t => t.IsActive)
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .Select(t => new QuoteTemplateSelectDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                ThumbnailBase64 = t.ThumbnailBase64,
                IsLegacy = false
            })
            .ToListAsync();
        
        // Combine with legacy templates (legacy first for backwards compatibility)
        var allTemplates = new List<QuoteTemplateSelectDto>();
        allTemplates.AddRange(LegacyTemplates);
        allTemplates.AddRange(customTemplates);
        
        return allTemplates;
    }

    public async Task<QuoteTemplateDetailDto?> GetTemplateByIdAsync(int id)
    {
        var template = await _db.QuotePdfTemplates
            .FirstOrDefaultAsync(t => t.Id == id);
        
        if (template == null) return null;
        
        var definition = ParseDefinition(template.TemplateDefinition);
        
        return new QuoteTemplateDetailDto
        {
            Id = template.Id,
            Name = template.Name,
            Description = template.Description,
            Icon = template.Icon,
            IsSystem = template.IsSystem,
            IsActive = template.IsActive,
            Definition = definition,
            ThumbnailBase64 = template.ThumbnailBase64,
            SortOrder = template.SortOrder,
            CreatedAt = template.CreatedAt,
            UpdatedAt = template.UpdatedAt
        };
    }

    public async Task<QuotePdfTemplate> CreateTemplateAsync(QuoteTemplateCreateDto dto)
    {
        var maxSortOrder = await _db.QuotePdfTemplates.MaxAsync(t => (int?)t.SortOrder) ?? 0;
        
        var template = new QuotePdfTemplate
        {
            Name = dto.Name,
            Description = dto.Description,
            Icon = dto.Icon,
            IsSystem = false,
            IsActive = dto.IsActive,
            TemplateDefinition = SerializeDefinition(dto.Definition),
            SortOrder = maxSortOrder + 1
        };
        
        _db.QuotePdfTemplates.Add(template);
        await _db.SaveChangesAsync();
        
        _logger.LogInformation("Created quote template {TemplateName} with ID {TemplateId}", template.Name, template.Id);
        
        return template;
    }

    public async Task<QuotePdfTemplate?> UpdateTemplateAsync(int id, QuoteTemplateCreateDto dto)
    {
        var template = await _db.QuotePdfTemplates.FindAsync(id);
        if (template == null) return null;
        
        // Don't allow editing system templates (except active status)
        if (template.IsSystem)
        {
            template.IsActive = dto.IsActive;
        }
        else
        {
            template.Name = dto.Name;
            template.Description = dto.Description;
            template.Icon = dto.Icon;
            template.IsActive = dto.IsActive;
            template.TemplateDefinition = SerializeDefinition(dto.Definition);
        }
        
        await _db.SaveChangesAsync();
        
        _logger.LogInformation("Updated quote template {TemplateId}", id);
        
        return template;
    }

    public async Task<bool> DeleteTemplateAsync(int id)
    {
        var template = await _db.QuotePdfTemplates.FindAsync(id);
        if (template == null || template.IsSystem) return false;
        
        _db.QuotePdfTemplates.Remove(template);
        await _db.SaveChangesAsync();
        
        _logger.LogInformation("Deleted quote template {TemplateId}", id);
        
        return true;
    }

    public async Task<QuotePdfTemplate?> DuplicateTemplateAsync(int id, string newName)
    {
        var source = await _db.QuotePdfTemplates.FindAsync(id);
        if (source == null) return null;
        
        var maxSortOrder = await _db.QuotePdfTemplates.MaxAsync(t => (int?)t.SortOrder) ?? 0;
        
        var duplicate = new QuotePdfTemplate
        {
            Name = newName,
            Description = source.Description,
            IsSystem = false, // Duplicates are never system templates
            IsActive = true,
            TemplateDefinition = source.TemplateDefinition,
            SortOrder = maxSortOrder + 1
        };
        
        _db.QuotePdfTemplates.Add(duplicate);
        await _db.SaveChangesAsync();
        
        _logger.LogInformation("Duplicated quote template {SourceId} as {NewId} ({NewName})", 
            id, duplicate.Id, newName);
        
        return duplicate;
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var template = await _db.QuotePdfTemplates.FindAsync(id);
        if (template == null) return false;
        
        template.IsActive = !template.IsActive;
        await _db.SaveChangesAsync();
        
        return true;
    }

    public async Task<string> RenderTemplateAsync(int templateId, QuotePdfViewModel viewModel)
    {
        var template = await GetTemplateByIdAsync(templateId);
        if (template == null)
            throw new InvalidOperationException($"Template {templateId} not found");
        
        return RenderTemplate(template.Definition, viewModel);
    }

    public QuoteTemplateDefinition GetDefaultDefinition()
    {
        return new QuoteTemplateDefinition
        {
            PageSettings = new PageSettings
            {
                Size = "A4",
                Orientation = "portrait",
                Margins = new PageMargins { Top = 15, Bottom = 20, Left = 15, Right = 15 }
            },
            Header = new TemplateSection
            {
                Blocks = new List<TemplateBlock>
                {
                    new() { Type = "logo", Position = "left", Settings = new() { ["maxHeight"] = 50 } },
                    new() { Type = "text", Position = "left", Content = "{{AgencyName}}", CssClass = "agency-name" },
                    new() { Type = "quoteInfo", Position = "right" }
                }
            },
            Body = new TemplateSection
            {
                Blocks = new List<TemplateBlock>
                {
                    new() { Type = "clientInfo", Position = "full" },
                    new() { Type = "inventoryTable", Position = "full" },
                    new() { Type = "notes", Position = "full", ShowWhen = "hasNotes" }
                }
            },
            Footer = new TemplateSection
            {
                Blocks = new List<TemplateBlock>
                {
                    new() { Type = "text", Position = "center", Content = "{{FooterText}}" },
                    new() { Type = "pageNumber", Position = "center" }
                }
            },
            Styles = new TemplateStyles
            {
                PrimaryColor = "#2563EB",
                SecondaryColor = "#10B981",
                FontFamily = "Segoe UI, Tahoma, Geneva, Verdana, sans-serif",
                FontSize = 11,
                HeaderStyle = "modern",
                TableStyle = "grid",
                CardStyle = "shadow"
            }
        };
    }

    public Task<string?> GenerateThumbnailAsync(int templateId, QuotePdfViewModel sampleData)
    {
        // Thumbnail generation would require rendering the PDF and taking a screenshot
        // This would be done via PuppeteerSharp, but for now we return null
        // The UI can show a placeholder or generate on-demand
        return Task.FromResult<string?>(null);
    }

    // =============================================================================
    // PRIVATE HELPERS
    // =============================================================================

    private static QuoteTemplateDefinition ParseDefinition(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "{}")
            return new QuoteTemplateDefinition();
        
        try
        {
            return JsonSerializer.Deserialize<QuoteTemplateDefinition>(json, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) 
                ?? new QuoteTemplateDefinition();
        }
        catch
        {
            return new QuoteTemplateDefinition();
        }
    }

    private static string SerializeDefinition(QuoteTemplateDefinition definition)
    {
        return JsonSerializer.Serialize(definition, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        });
    }

    /// <summary>
    /// Renders a template definition to HTML for PDF generation.
    /// </summary>
    private string RenderTemplate(QuoteTemplateDefinition def, QuotePdfViewModel vm)
    {
        var sb = new StringBuilder();
        
        // HTML shell
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html>");
        sb.AppendLine("<head>");
        sb.AppendLine("<meta charset=\"utf-8\" />");
        sb.AppendLine($"<title>Quote {vm.ReferenceNumber}</title>");
        sb.AppendLine("<style>");
        sb.AppendLine(GenerateStyles(def));
        sb.AppendLine("</style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("<div class=\"pdf-page\">");
        
        // Header
        if (def.Header.Blocks.Any())
        {
            sb.AppendLine("<div class=\"pdf-header\">");
            foreach (var block in def.Header.Blocks)
            {
                if (ShouldRenderBlock(block, vm))
                    sb.AppendLine(RenderBlock(block, vm));
            }
            sb.AppendLine("</div>");
        }
        
        // Body
        sb.AppendLine("<div class=\"pdf-body\">");
        foreach (var block in def.Body.Blocks)
        {
            if (ShouldRenderBlock(block, vm))
                sb.AppendLine(RenderBlock(block, vm));
        }
        sb.AppendLine("</div>");
        
        // Footer
        if (def.Footer.Blocks.Any())
        {
            sb.AppendLine("<div class=\"pdf-footer\">");
            foreach (var block in def.Footer.Blocks)
            {
                if (ShouldRenderBlock(block, vm))
                    sb.AppendLine(RenderBlock(block, vm));
            }
            sb.AppendLine("</div>");
        }
        
        sb.AppendLine("</div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        
        return sb.ToString();
    }

    private string GenerateStyles(QuoteTemplateDefinition def)
    {
        var s = def.Styles;
        var p = def.PageSettings;
        
        return $@"
@@page {{
    size: {p.Size} {p.Orientation};
    margin: {p.Margins.Top}mm {p.Margins.Right}mm {p.Margins.Bottom}mm {p.Margins.Left}mm;
    
    @@bottom-center {{
        content: ""Page "" counter(page) "" of "" counter(pages);
        font-size: 9px;
        color: #9CA3AF;
    }}
}}

* {{
    box-sizing: border-box;
    margin: 0;
    padding: 0;
}}

body {{
    font-family: {s.FontFamily};
    font-size: {s.FontSize}px;
    color: #1F2937;
    line-height: 1.4;
}}

.pdf-page {{
    width: 100%;
    max-width: 180mm;
    margin: 0 auto;
}}

.pdf-header {{
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    border-bottom: 3px solid {s.PrimaryColor};
    padding-bottom: 15px;
    margin-bottom: 20px;
}}

.pdf-body {{
    margin-bottom: 20px;
}}

.pdf-footer {{
    margin-top: 30px;
    padding-top: 15px;
    border-top: 1px solid #E5E7EB;
    text-align: center;
    font-size: 9px;
    color: #9CA3AF;
}}

.agency-name {{
    font-size: 24px;
    font-weight: 700;
    color: {s.PrimaryColor};
    margin-bottom: 5px;
}}

.agency-logo {{
    max-height: 50px;
    max-width: 150px;
    margin-bottom: 5px;
}}

.agency-contact {{
    font-size: 10px;
    color: #6B7280;
}}

.quote-info {{
    text-align: right;
}}

.quote-title {{
    font-size: 20px;
    font-weight: 700;
    color: #1F2937;
}}

.quote-ref {{
    font-size: 14px;
    color: {s.PrimaryColor};
    font-weight: 600;
    margin-bottom: 5px;
}}

.quote-meta {{
    font-size: 10px;
    color: #6B7280;
}}

.client-info {{
    margin-bottom: 20px;
    padding: 12px;
    background: #F9FAFB;
    border-radius: 4px;
}}

.client-name {{
    font-size: 14px;
    font-weight: 600;
    color: #1F2937;
}}

.client-detail {{
    font-size: 11px;
    color: #6B7280;
}}

/* Rate Grid */
.rate-grid {{
    width: 100%;
    border-collapse: collapse;
    margin-bottom: 15px;
}}

.rate-grid th {{
    background: #1F2937;
    color: white;
    padding: 8px 10px;
    text-align: center;
    font-weight: 600;
    font-size: 10px;
}}

.rate-grid th:first-child {{
    text-align: left;
    width: 40%;
}}

.rate-grid td {{
    padding: 8px 10px;
    border-bottom: 1px solid #E5E7EB;
    font-size: 10px;
}}

.rate-grid .rate-cell {{
    text-align: center;
    font-weight: 600;
}}

/* Inventory Section */
.inventory-section {{
    margin-bottom: 25px;
    page-break-inside: avoid;
}}

.item-header {{
    display: flex;
    gap: 15px;
    margin-bottom: 12px;
}}

.item-image {{
    width: 100px;
    height: 70px;
    border-radius: 4px;
    overflow: hidden;
    flex-shrink: 0;
    background: #f3f4f6;
}}

.item-image img {{
    width: 100%;
    height: 100%;
    object-fit: cover;
}}

.item-info h3 {{
    font-size: 16px;
    color: #1F2937;
    margin-bottom: 3px;
}}

.item-rating {{
    color: #F59E0B;
    font-size: 11px;
}}

.item-destination {{
    font-size: 11px;
    color: #6B7280;
}}

.meal-badge {{
    display: inline-block;
    padding: 3px 8px;
    background: #ECFDF5;
    color: #047857;
    font-size: 10px;
    border-radius: 4px;
    font-weight: 500;
}}

.quote-notes {{
    margin-top: 20px;
    padding: 12px;
    background: #ECFDF5;
    border-radius: 4px;
    border-left: 3px solid {s.SecondaryColor};
}}

.quote-notes strong {{
    font-size: 11px;
    color: #047857;
}}

.divider {{
    border-top: 1px solid #E5E7EB;
    margin: 15px 0;
}}

.spacer {{
    height: 20px;
}}

{s.CustomCss ?? ""}
";
    }

    private bool ShouldRenderBlock(TemplateBlock block, QuotePdfViewModel vm)
    {
        if (string.IsNullOrEmpty(block.ShowWhen)) return true;
        
        return block.ShowWhen switch
        {
            "hasNotes" => !string.IsNullOrEmpty(vm.Notes),
            "hasImages" => vm.ShowImages,
            "hasFooter" => vm.ShowFooter,
            "hasMealPlan" => vm.ShowMealPlan,
            "hasLogo" => !string.IsNullOrEmpty(vm.AgencyLogoUrl),
            _ => true
        };
    }

    private string RenderBlock(TemplateBlock block, QuotePdfViewModel vm)
    {
        var cssClass = !string.IsNullOrEmpty(block.CssClass) ? $" class=\"{block.CssClass}\"" : "";
        
        return block.Type switch
        {
            "logo" => RenderLogoBlock(vm),
            "text" => $"<div{cssClass}>{ReplaceVariables(block.Content ?? "", vm)}</div>",
            "quoteInfo" => RenderQuoteInfoBlock(vm),
            "clientInfo" => RenderClientInfoBlock(vm),
            "inventoryTable" => RenderInventoryTableBlock(vm),
            "inventoryCards" => RenderInventoryCardsBlock(vm),
            "inventoryList" => RenderInventoryListBlock(vm),
            "notes" => RenderNotesBlock(vm),
            "divider" => "<div class=\"divider\"></div>",
            "spacer" => $"<div class=\"spacer\" style=\"height: {block.Settings?.GetValueOrDefault("height", 20)}px\"></div>",
            "pageNumber" => "<div class=\"page-number\"></div>", // Handled by CSS @page
            _ => $"<!-- Unknown block type: {block.Type} -->"
        };
    }

    private string RenderLogoBlock(QuotePdfViewModel vm)
    {
        if (!string.IsNullOrEmpty(vm.AgencyLogoUrl))
            return $"<img src=\"{vm.AgencyLogoUrl}\" alt=\"{vm.AgencyName}\" class=\"agency-logo\" />";
        return $"<div class=\"agency-name\">{vm.AgencyName}</div>";
    }

    private string RenderQuoteInfoBlock(QuotePdfViewModel vm)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<div class=\"quote-info\">");
        sb.AppendLine("<div class=\"quote-title\">RATE QUOTE</div>");
        sb.AppendLine($"<div class=\"quote-ref\">{vm.ReferenceNumber}</div>");
        sb.AppendLine($"<div class=\"quote-meta\">Date: {vm.CreatedAt:dd MMMM yyyy}</div>");
        if (vm.ValidUntil.HasValue)
            sb.AppendLine($"<div class=\"quote-meta\">Valid Until: {vm.ValidUntil.Value:dd MMM yyyy}</div>");
        sb.AppendLine("</div>");
        return sb.ToString();
    }

    private string RenderClientInfoBlock(QuotePdfViewModel vm)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<div class=\"client-info\">");
        sb.AppendLine($"<div class=\"client-name\">Prepared for: {vm.ClientName}</div>");
        if (!string.IsNullOrEmpty(vm.ClientEmail))
            sb.AppendLine($"<div class=\"client-detail\">{vm.ClientEmail}</div>");
        if (!string.IsNullOrEmpty(vm.ClientPhone))
            sb.AppendLine($"<div class=\"client-detail\">Tel: {vm.ClientPhone}</div>");
        sb.AppendLine("</div>");
        return sb.ToString();
    }

    private string RenderInventoryTableBlock(QuotePdfViewModel vm)
    {
        var sb = new StringBuilder();
        
        foreach (var group in vm.InventoryGroups)
        {
            foreach (var item in group.Items)
            {
                sb.AppendLine("<div class=\"inventory-section\">");
                
                // Item header
                sb.AppendLine("<div class=\"item-header\">");
                if (vm.ShowImages && !string.IsNullOrEmpty(item.ImageUrl))
                {
                    sb.AppendLine($"<div class=\"item-image\"><img src=\"{item.ImageUrl}\" alt=\"{item.Name}\" /></div>");
                }
                sb.AppendLine("<div class=\"item-info\">");
                sb.AppendLine($"<h3>{item.Name}");
                if (item.Rating.HasValue)
                    sb.AppendLine($"<span class=\"item-rating\">{item.StarsDisplay}</span>");
                sb.AppendLine("</h3>");
                if (!string.IsNullOrEmpty(item.Destination))
                    sb.AppendLine($"<div class=\"item-destination\">{item.Destination}</div>");
                if (vm.ShowMealPlan && !string.IsNullOrEmpty(item.MealPlan))
                    sb.AppendLine($"<span class=\"meal-badge\">{item.MealPlanCode} - {item.MealPlan}</span>");
                sb.AppendLine("</div>");
                sb.AppendLine("</div>");
                
                // Rate table (hotel vs non-hotel)
                if (item.Type == AgencyCardPro.Modules.Inventory.Entities.InventoryType.Hotel && 
                    item.Seasons.Any() && item.RoomTypes.Any())
                {
                    sb.AppendLine(RenderHotelRateTable(item, vm));
                }
                else if (item.Seasons.Any() && item.Categories.Any())
                {
                    sb.AppendLine(RenderNonHotelRateTable(item, vm));
                }
                
                sb.AppendLine("</div>");
            }
        }
        
        return sb.ToString();
    }

    private string RenderHotelRateTable(QuoteItemDto item, QuotePdfViewModel vm)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<table class=\"rate-grid\">");
        sb.AppendLine("<thead><tr>");
        sb.AppendLine("<th>Season / Dates</th>");
        foreach (var rt in item.RoomTypes)
            sb.AppendLine($"<th>{rt.Code}</th>");
        sb.AppendLine("</tr></thead>");
        sb.AppendLine("<tbody>");
        
        foreach (var season in item.Seasons)
        {
            sb.AppendLine("<tr>");
            sb.AppendLine($"<td><strong>{season.Name}</strong><br/><small>{season.DateRange}</small></td>");
            foreach (var rt in item.RoomTypes)
            {
                var rate = season.Rates.FirstOrDefault(r => r.RoomTypeId == rt.Id);
                if (rate != null)
                    sb.AppendLine($"<td class=\"rate-cell\">{vm.FormatPrice(rate.SellingPrice)}</td>");
                else
                    sb.AppendLine("<td class=\"rate-cell\">-</td>");
            }
            sb.AppendLine("</tr>");
        }
        
        sb.AppendLine("</tbody></table>");
        return sb.ToString();
    }

    private string RenderNonHotelRateTable(QuoteItemDto item, QuotePdfViewModel vm)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<table class=\"rate-grid\">");
        sb.AppendLine("<thead><tr>");
        sb.AppendLine("<th>Category</th>");
        foreach (var season in item.Seasons)
            sb.AppendLine($"<th>{season.Name}</th>");
        sb.AppendLine("</tr></thead>");
        sb.AppendLine("<tbody>");
        
        foreach (var cat in item.Categories)
        {
            sb.AppendLine("<tr>");
            sb.AppendLine($"<td><strong>{cat.Name}</strong>");
            if (!string.IsNullOrEmpty(cat.Description))
                sb.AppendLine($"<br/><small>{cat.Description}</small>");
            sb.AppendLine("</td>");
            foreach (var sr in cat.SeasonRates)
            {
                if (sr.SellingPrice > 0)
                    sb.AppendLine($"<td class=\"rate-cell\">{vm.FormatPrice(sr.SellingPrice)}</td>");
                else
                    sb.AppendLine("<td class=\"rate-cell\">-</td>");
            }
            sb.AppendLine("</tr>");
        }
        
        sb.AppendLine("</tbody></table>");
        return sb.ToString();
    }

    private string RenderInventoryCardsBlock(QuotePdfViewModel vm)
    {
        // Alternative card-based layout - similar to table but styled as cards
        return RenderInventoryTableBlock(vm); // For now, same as table
    }

    private string RenderInventoryListBlock(QuotePdfViewModel vm)
    {
        // Alternative list-based layout - similar to table but styled as list
        return RenderInventoryTableBlock(vm); // For now, same as table
    }

    private string RenderNotesBlock(QuotePdfViewModel vm)
    {
        if (string.IsNullOrEmpty(vm.Notes)) return "";
        return $"<div class=\"quote-notes\"><strong>Notes:</strong> {vm.Notes}</div>";
    }

    private string ReplaceVariables(string template, QuotePdfViewModel vm)
    {
        return template
            .Replace("{{AgencyName}}", vm.AgencyName)
            .Replace("{{ClientName}}", vm.ClientName)
            .Replace("{{ClientEmail}}", vm.ClientEmail ?? "")
            .Replace("{{ClientPhone}}", vm.ClientPhone ?? "")
            .Replace("{{ReferenceNumber}}", vm.ReferenceNumber)
            .Replace("{{Date}}", vm.CreatedAt.ToString("dd MMMM yyyy"))
            .Replace("{{ValidUntil}}", vm.ValidUntil?.ToString("dd MMM yyyy") ?? "")
            .Replace("{{CurrencyCode}}", vm.CurrencyCode)
            .Replace("{{CurrencySymbol}}", vm.CurrencySymbol)
            .Replace("{{MarkupPercentage}}", vm.MarkupPercentage.ToString("N1"))
            .Replace("{{FooterText}}", vm.AgencyFooterText ?? "Terms & Conditions Apply")
            .Replace("{{AgencyPhone}}", vm.AgencyPhone ?? "")
            .Replace("{{AgencyEmail}}", vm.AgencyEmail ?? "")
            .Replace("{{AgencyWebsite}}", vm.AgencyWebsite ?? "")
            .Replace("{{AgencyAddress}}", vm.AgencyAddress ?? "");
    }
}
